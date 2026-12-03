// The page right-click ▸ Help on an Alpaca4d component opens, /docs/component.html?name=Support&type=Elastic:
// it sends the reader on to that component's page, wherever it is now. The plugin only knows this one
// address, so a version already installed keeps finding its pages when they move or are renamed.
//
// A component's page is the one with its title line, "`Support (Alpaca4d)` — **Alpaca4d ▸ 02_Element**",
// as for its picture. Names are compared as the docs title them: without "(Alpaca4d)", spaces
// (some names start with one or two, to come first in their toolbar group) and case.
//
// A switcher sends the type it is set to, as its drop-down shows it, which is how the page's
// "### Inputs — <type>" headings name it too. A component on two pages (ForceBeamColumn, and its
// WithHinges type on a page of its own) goes to the one with that type's heading, else to the one
// with the most types. The type goes on in the address, and the page opens on its tab (the
// theme's index.js). A name with no page shows a line saying so, with a link to the docs.

import fs from "node:fs";
import path from "node:path";

const TITLE = /^`([^`]+)`\s*—\s*\*\*Alpaca4d/gm;
const TYPE = /^### Inputs —\s*(.+?)\s*$/gm;

// The same in the browser, below: keep the two alike.
export const canonical = (name) => name.replace(/\(Alpaca4d\)/g, " ").trim().split(/\s+/).join(" ").toLowerCase();

/** Every component's pages: { "support": [{ url: "/docs/basics/elements/support.html", types: ["Rigid", …] }] }. */
export function componentPages(docRoot, base) {
  const pages = {};
  const walk = (dir) => {
    for (const e of fs.readdirSync(dir, { withFileTypes: true })) {
      if (e.name.startsWith(".")) continue;
      const abs = path.join(dir, e.name);
      if (e.isDirectory()) { walk(abs); continue; }
      if (!e.name.endsWith(".md")) continue;
      const text = fs.readFileSync(abs, "utf8");
      const names = [...text.matchAll(TITLE)].map((m) => canonical(m[1]));
      if (!names.length) continue;
      const rel = path.relative(docRoot, abs).split(path.sep).join("/")
        .replace(/(^|\/)README\.md$/, "$1index.md").replace(/\.md$/, ".html");
      const url = base + rel.split("/").map(encodeURIComponent).join("/");
      const types = [...text.matchAll(TYPE)].map((m) => m[1]);
      for (const name of new Set(names)) (pages[name] ||= []).push({ url, types });
    }
  };
  walk(docRoot);
  for (const list of Object.values(pages)) list.sort((a, b) => b.types.length - a.types.length || a.url.localeCompare(b.url));
  return pages;
}

/** Writes component.html into the site's public folder, served at <base>component.html. */
export function writeComponentLinks(docRoot, publicDir, base) {
  const pages = componentPages(docRoot, base);
  fs.writeFileSync(path.join(publicDir, "component.html"), page(pages, base));
  return Object.keys(pages).length;
}

const page = (pages, base) => `<!doctype html>
<html lang="en">
<head>
<meta charset="utf-8">
<meta name="viewport" content="width=device-width, initial-scale=1">
<meta name="robots" content="noindex">
<title>Alpaca4d docs</title>
<style>
  :root { --bg: #ffffff; --text: #1b1b1f; --muted: #67676c; --brand: #011efe; }
  @media (prefers-color-scheme: dark) { :root { --bg: #1b1b1f; --text: #dfdfd6; --muted: #98989f; --brand: #8fb3ff; } }
  body { margin: 0; background: var(--bg); color: var(--text); font: 16px/1.6 "Overpass", ui-sans-serif, system-ui, -apple-system, "Segoe UI", sans-serif; }
  main { max-width: 640px; margin: 0 auto; padding: 64px 16px; }
  h1 { font-size: 24px; margin: 0 0 12px; }
  p { margin: 0 0 12px; color: var(--muted); }
  a { color: var(--brand); }
</style>
</head>
<body>
<main>
  <h1 id="title">Opening the docs…</h1>
  <p id="text"></p>
  <p><a href="${base}">Alpaca4d docs</a></p>
</main>
<script>
  const PAGES = ${JSON.stringify(pages)};
  const canonical = (name) => name.replace(/\\(Alpaca4d\\)/g, " ").trim().split(/\\s+/).join(" ").toLowerCase();
  const query = new URLSearchParams(location.search);
  const name = query.get("name") || "";
  const type = query.get("type") || "";
  const list = PAGES[canonical(name)];
  if (list) {
    // The page with the type's own heading, else one whose heading begins the type or is begun by
    // it (a drop-down may shorten a name: CentralDiff), else the one with the most types.
    const t = type.toLowerCase();
    const has = (p, test) => p.types.some((label) => test(label.toLowerCase()));
    const page = (t && (list.find((p) => has(p, (l) => l === t)) || list.find((p) => has(p, (l) => l.startsWith(t) || t.startsWith(l))))) || list[0];
    location.replace(page.url + (type ? "?type=" + encodeURIComponent(type) : "") + location.hash);
  } else {
    document.getElementById("title").textContent = name ? "No page for " + name + " yet" : "No component named";
    document.getElementById("text").textContent = name
      ? "The docs have no page for this component yet. Search the docs for it, from the top of any page."
      : "This page opens a component's page in the docs, from Help in its right-click menu in Grasshopper.";
  }
</script>
</body>
</html>
`;
