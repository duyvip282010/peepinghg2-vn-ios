#!/usr/bin/env python3
"""
Deterministic GUID remapper & pre-flight verifier for PeepingHG2 VN iOS.

1. Maps AssetRipper DLL (old_dll_guid, md4_fileID) script references to real
   UPM / source .cs script GUIDs using Tools/dll_fileid_to_class.json.
2. Fixes case-insensitive filename collisions in Assets/AssetBundles/ while
   preserving each file's .meta GUID so zero asset references break.
3. Supports --strict to exit non-zero if any target DLL m_Script ref remains
   unresolved after remapping.
"""
import argparse
import json
import os
import re
import sys
import tarfile
from collections import Counter, defaultdict

YAML_EXTS = {
    ".unity", ".prefab", ".asset", ".controller",
    ".anim", ".playable", ".mat", ".overridecontroller",
}

META_GUID_RE = re.compile(r"^guid:\s*([0-9a-f]{32})", re.M)
NS_RE = re.compile(r"^\s*namespace\s+([A-Za-z0-9_.]+)", re.M)
# Match class/struct declarations (skip comments roughly by stripping line comments)
TYPE_RE = re.compile(
    r"\b(?:public|internal|protected|private)?\s*(?:sealed|abstract|partial|static|readonly|\s)*\b(?:class|struct)\s+([A-Za-z_][A-Za-z0-9_]*)"
)
REF_RE = re.compile(r"(\{fileID:\s*)(-?\d+)(,\s*guid:\s*)([0-9a-f]{32})(,\s*type:\s*\d+\})")
SCRIPT_LINE_RE = re.compile(r"m_Script:\s*\{fileID:\s*(-?\d+),\s*guid:\s*([0-9a-f]{32}),\s*type:\s*\d+\}")


def strip_comments(src: str) -> str:
    src = re.sub(r"/\*.*?\*/", "", src, flags=re.S)
    src = re.sub(r"//[^\n]*", "", src)
    return src


def score_path(path: str) -> int:
    p = path.replace("\\", "/")
    s = 0
    if "/Runtime/" in p or "/src/" in p or "/platforms/" in p:
        s += 10
    if "/Editor/" in p:
        s -= 50
    if "/Tests/" in p or "/Samples~/" in p or "/DocCodeSamples" in p:
        s -= 100
    if "/PackageCache/" in p:
        s += 5
    return s


def index_cs_file(full_path: str, src: str, meta_txt: str, exact_idx: dict, name_idx: dict):
    mg = META_GUID_RE.search(meta_txt)
    if not mg:
        return
    guid = mg.group(1)
    stem = os.path.splitext(os.path.basename(full_path))[0]
    cleaned = strip_comments(src)
    # Collect namespaces (simple top-level heuristic: handles file-scoped and block namespaces)
    ns_matches = list(NS_RE.finditer(cleaned))
    default_ns = ns_matches[0].group(1) if ns_matches else ""
    sc = score_path(full_path)

    # Track namespace per character offset
    def ns_at(pos: int) -> str:
        cur = ""
        for nm in ns_matches:
            if nm.start() <= pos:
                cur = nm.group(1)
            else:
                break
        return cur

    seen = set()
    for tm in TYPE_RE.finditer(cleaned):
        cls = tm.group(1)
        ns = ns_at(tm.start()) if ns_matches else default_ns
        key = (ns, cls)
        if key in seen:
            continue
        seen.add(key)
        bonus = 20 if cls == stem else 0
        # Avoid indexing helper subclasses over the file's primary class
        entry = (sc + bonus, guid, full_path)
        exact_idx[key].append(entry)
        name_idx[cls].append(entry)

    # Ensure filename itself maps even if regex missed tricky syntax
    if (default_ns, stem) not in seen:
        entry = (sc + 5, guid, full_path)
        exact_idx[(default_ns, stem)].append(entry)
        name_idx[stem].append(entry)


def scan_roots(roots: list[str]):
    exact_idx = defaultdict(list)
    name_idx = defaultdict(list)
    cs_count = 0
    tgz_count = 0

    for root in roots:
        if not root or not os.path.exists(root):
            continue
        if os.path.isfile(root) and root.endswith(".tgz"):
            tgz_count += _scan_tgz(root, exact_idx, name_idx)
            continue
        for dirpath, dirnames, filenames in os.walk(root):
            # Skip huge irrelevant dirs
            dirnames[:] = [d for d in dirnames if d not in (".git", "Samples~", "Documentation~")]
            fset = set(filenames)
            for fn in filenames:
                if fn.endswith(".tgz"):
                    tgz_count += _scan_tgz(os.path.join(dirpath, fn), exact_idx, name_idx)
                elif fn.endswith(".cs") and (fn + ".meta") in fset:
                    fp = os.path.join(dirpath, fn)
                    try:
                        src = open(fp, "r", encoding="utf-8", errors="ignore").read()
                        meta_txt = open(fp + ".meta", "r", encoding="utf-8", errors="ignore").read(400)
                        index_cs_file(fp, src, meta_txt, exact_idx, name_idx)
                        cs_count += 1
                    except OSError:
                        pass
    print(f"[remap_guids] Indexed {cs_count} .cs files on disk + {tgz_count} .cs files in .tgz packages")
    return exact_idx, name_idx


def _scan_tgz(tgz_path: str, exact_idx: dict, name_idx: dict) -> int:
    count = 0
    try:
        with tarfile.open(tgz_path, "r:gz") as tf:
            members = {m.name: m for m in tf.getmembers() if m.isfile()}
            for name, m in members.items():
                if name.endswith(".cs") and (name + ".meta") in members:
                    if "/Samples~/" in name or "/Documentation~/" in name:
                        continue
                    try:
                        src = tf.extractfile(m).read().decode("utf-8", errors="ignore")
                        meta_txt = tf.extractfile(members[name + ".meta"]).read(400).decode("utf-8", errors="ignore")
                        index_cs_file(f"{tgz_path}::{name}", src, meta_txt, exact_idx, name_idx)
                        count += 1
                    except Exception:
                        pass
    except Exception as e:
        print(f"[remap_guids] WARN skipping {tgz_path}: {e}")
    return count


def best_guid(candidates: list[tuple[int, str, str]]) -> str | None:
    if not candidates:
        return None
    candidates_sorted = sorted(candidates, key=lambda x: x[0], reverse=True)
    return candidates_sorted[0][1]


def build_guid_resolution(fileid_map: dict, exact_idx: dict, name_idx: dict):
    resolved = {}  # (old_guid, old_fid_str) -> new_guid
    stats = Counter()
    for old_guid, fids in fileid_map.items():
        for fid, info in fids.items():
            ns = info["ns"]
            cls = info["cls"]
            dll = info["dll"]
            g = best_guid(exact_idx.get((ns, cls), []))
            if not g and ns:
                # Fallback: only match by class name when unambiguous or high-scoring runtime match
                cands = [c for c in name_idx.get(cls, []) if c[0] >= 0]
                if len({c[1] for c in cands}) == 1:
                    g = cands[0][1]
            if g:
                resolved[(old_guid, fid)] = g
                stats[f"{dll}:resolved"] += 1
            else:
                stats[f"{dll}:unindexed"] += 1
    return resolved, stats


def fix_case_collisions(base_dir: str) -> int:
    if not os.path.isdir(base_dir):
        return 0
    renamed = 0
    for dirpath, dirnames, filenames in os.walk(base_dir):
        by_lower = defaultdict(list)
        for fn in filenames:
            if fn.endswith(".meta"):
                continue
            by_lower[fn.lower()].append(fn)
        for low, group in by_lower.items():
            if len(group) <= 1:
                continue
            group_sorted = sorted(group)
            # Keep the first sorted name; rename colliding siblings while keeping their .meta paired
            for idx, fn in enumerate(group_sorted[1:], start=1):
                stem, ext = os.path.splitext(fn)
                new_fn = f"{stem}__dup{idx}{ext}"
                while os.path.exists(os.path.join(dirpath, new_fn)):
                    idx += 1
                    new_fn = f"{stem}__dup{idx}{ext}"
                old_p = os.path.join(dirpath, fn)
                new_p = os.path.join(dirpath, new_fn)
                os.rename(old_p, new_p)
                if os.path.exists(old_p + ".meta"):
                    os.rename(old_p + ".meta", new_p + ".meta")
                print(f"[case-fix] {os.path.join(dirpath, fn)} -> {new_fn}")
                renamed += 1
    return renamed


def remap_yaml_dirs(dirs: list[str], target_dlls: dict, fileid_map: dict, resolved: dict, dry_run: bool = False):
    files_changed = 0
    refs_changed = 0
    unresolved = Counter()
    unresolved_examples = {}

    for d in dirs:
        if not os.path.isdir(d):
            continue
        for dirpath, dirnames, filenames in os.walk(d):
            dirnames[:] = [x for x in dirnames if x != ".git"]
            for fn in filenames:
                if os.path.splitext(fn)[1].lower() not in YAML_EXTS:
                    continue
                fp = os.path.join(dirpath, fn)
                try:
                    with open(fp, "r", encoding="utf-8", errors="ignore") as f:
                        head = f.read(16)
                        if not head.startswith("%YAML"):
                            continue
                        txt = head + f.read()
                except OSError:
                    continue

                file_refs = 0

                def repl(m):
                    nonlocal file_refs
                    prefix, fid, mid, guid, suffix = m.groups()
                    if guid not in target_dlls:
                        return m.group(0)
                    new_g = resolved.get((guid, fid))
                    if new_g:
                        file_refs += 1
                        return f"{prefix}11500000{mid}{new_g}{suffix}"
                    key = (target_dlls[guid], guid, fid)
                    unresolved[key] += 1
                    if key not in unresolved_examples:
                        info = fileid_map.get(guid, {}).get(fid, {})
                        unresolved_examples[key] = (
                            f"{info.get('ns', '?')}.{info.get('cls', '?')}",
                            fp,
                        )
                    return m.group(0)

                new_txt = REF_RE.sub(repl, txt)
                if file_refs > 0:
                    files_changed += 1
                    refs_changed += file_refs
                    if not dry_run:
                        with open(fp, "w", encoding="utf-8", newline="") as f:
                            f.write(new_txt)

    return files_changed, refs_changed, unresolved, unresolved_examples


def verify_no_dangling(dirs: list[str], forbidden_guids: dict, fileid_map: dict):
    bad = Counter()
    examples = {}
    for d in dirs:
        if not os.path.isdir(d):
            continue
        for dirpath, dirnames, filenames in os.walk(d):
            dirnames[:] = [x for x in dirnames if x != ".git"]
            for fn in filenames:
                if os.path.splitext(fn)[1].lower() not in YAML_EXTS:
                    continue
                fp = os.path.join(dirpath, fn)
                try:
                    with open(fp, "r", encoding="utf-8", errors="ignore") as f:
                        head = f.read(16)
                        if not head.startswith("%YAML"):
                            continue
                        txt = head + f.read()
                except OSError:
                    continue
                for m in SCRIPT_LINE_RE.finditer(txt):
                    fid, g = m.group(1), m.group(2)
                    if g in forbidden_guids:
                        key = (forbidden_guids[g], g, fid)
                        bad[key] += 1
                        if key not in examples:
                            info = fileid_map.get(g, {}).get(fid, {})
                            examples[key] = (f"{info.get('ns', '?')}.{info.get('cls', '?')}", fp)
    return bad, examples


def main():
    ap = argparse.ArgumentParser()
    ap.add_argument("--map", default="Tools/dll_fileid_to_class.json")
    ap.add_argument("--package-roots", nargs="+", default=[])
    ap.add_argument("--scan-dirs", nargs="+", default=["Assets", "ProjectSettings"])
    ap.add_argument("--only-dlls", nargs="*", default=None, help="Restrict remapping to specific DLL names")
    ap.add_argument("--fix-case", action="store_true", help="Fix case-insensitive filename collisions in Assets/AssetBundles")
    ap.add_argument("--strict", action="store_true", help="Exit 1 if any target DLL m_Script ref remains unresolved")
    ap.add_argument("--dry-run", action="store_true")
    args = ap.parse_args()

    data = json.load(open(args.map, "r", encoding="utf-8"))
    dlls = data["dlls"]
    fileid_map = data["fileid_map"]

    if args.only_dlls:
        wanted = set(args.only_dlls)
        target_dlls = {g: n for g, n in dlls.items() if n in wanted or n.replace(".dll", "") in wanted}
    else:
        target_dlls = dict(dlls)

    print(f"[remap_guids] Target DLLs ({len(target_dlls)}): {sorted(target_dlls.values())}")

    if args.fix_case:
        rc = fix_case_collisions(os.path.join("Assets", "AssetBundles"))
        print(f"[remap_guids] Case collisions renamed: {rc}")

    exact_idx, name_idx = scan_roots(args.package_roots)
    resolved, stats = build_guid_resolution(
        {g: fileid_map[g] for g in target_dlls if g in fileid_map},
        exact_idx,
        name_idx,
    )
    print(f"[remap_guids] Type resolutions ready: {len(resolved)} (stats: {dict(sorted(stats.items()))})")

    files_chg, refs_chg, unresolved, ex = remap_yaml_dirs(
        args.scan_dirs, target_dlls, fileid_map, resolved, dry_run=args.dry_run
    )
    print(f"[remap_guids] {'DRY-RUN ' if args.dry_run else ''}Updated {refs_chg} refs across {files_chg} YAML files")

    if unresolved:
        print(f"[remap_guids] Unresolved refs ({sum(unresolved.values())} total, {len(unresolved)} unique):")
        for k, cnt in unresolved.most_common(40):
            cls, fp = ex[k]
            print(f"  {cnt:5d}x | {k[0]} | guid={k[1]} fid={k[2]} ({cls}) | ex={fp}")

    if args.strict:
        bad, bex = verify_no_dangling(args.scan_dirs, target_dlls, fileid_map)
        if bad:
            print(f"[remap_guids] STRICT FAIL: {sum(bad.values())} dangling m_Script refs remain!")
            for k, cnt in bad.most_common(40):
                cls, fp = bex[k]
                print(f"  {cnt:5d}x | {k[0]} | fid={k[2]} ({cls}) | ex={fp}")
            sys.exit(1)
        print("[remap_guids] STRICT OK: 0 dangling m_Script refs remain!")


if __name__ == "__main__":
    main()
