// Turns the GitBook docs in ../doc into the VitePress source folder ./src, and reads nothing
// back: ../doc stays exactly as GitBook syncs it.
//
// - README.md becomes index.md, and links to README.md follow.
// - {% hint style="…" %} becomes a VitePress container, {% file src="…" %} a download card, and
//   {% tabs %} a card with pills, which opens on the reader's own computer (tabsCard).
// - Every picture and file is copied into src/public and linked by absolute path, so a missing
//   picture shows as a broken image instead of failing the build.
// - A page's front-matter description is shown under its title, as GitBook does.
// - SUMMARY.md becomes the sidebar, in .vitepress/sidebar.generated.mjs.
// - A component's picture and its Inputs and Outputs tables become one card (cards.mjs).
// - component.html, which a component's right-click Help in Grasshopper opens, sends the reader to
//   the page with the component's title line (component-links.mjs).
// - GitBook's inline formulas, $$x$$ within a line, become MathJax's $x$; a formula on lines of
//   its own stays $$...$$, shown on its own.

import fs from "node:fs";
import path from "node:path";
import { fileURLToPath } from "node:url";
import { initCards, componentCards } from "./cards.mjs";
import { inlineMath } from "./math.mjs";
import { writeComponentLinks } from "./component-links.mjs";

const site = path.resolve(path.dirname(fileURLToPath(import.meta.url)), "..");
const DOC = path.resolve(site, "../doc");
const OUT = path.join(site, "src");
const PUBLIC = path.join(OUT, "public");
const BASE = "/docs/";

// .gitbook/assets is served as gitbook-assets: a folder starting with a dot is not served.
const publicPath = (rel) => rel.split(path.sep).join("/").replace(/^\.gitbook\/assets\//, "gitbook-assets/");
// Pictures are written without the base: Vite finds them in public/ and adds it. Links to
// files are left alone by Vite, so they carry the base themselves.
const toUrl = (rel, withBase) =>
  (withBase ? BASE : "/") + publicPath(rel).split("/").map((s) => encodeURIComponent(s).replace(/[()]/g, (c) => "%" + c.charCodeAt(0).toString(16).toUpperCase())).join("/");

const isRemote = (url) => /^([a-z][a-z0-9+.-]*:|\/\/|#|\/)/i.test(url);
const extOf = (url) => path.posix.extname(url.split(/[?#]/)[0]).toLowerCase();
// A page link the cards have already rendered ends in .html: it is not a file to copy.
const isAsset = (url) => !isRemote(url) && ![".md", ".html", ""].includes(extOf(url));
const isPage = (url) => !isRemote(url) && extOf(url) === ".md";

const missing = [];
function assetUrl(fromDir, url, withBase) {
  let clean = url.split(/[?#]/)[0];
  try { clean = decodeURIComponent(clean); } catch (e) { /* keep as written */ }
  const rel = path.posix.normalize(path.posix.join(fromDir, clean));
  if (!fs.existsSync(path.join(DOC, rel))) missing.push(`${fromDir}: ${url}`);
  return toUrl(rel, withBase);
}

const escapeHtml = (s) => s.replace(/&/g, "&amp;").replace(/</g, "&lt;").replace(/>/g, "&gt;").replace(/"/g, "&quot;");

function fileCard(href, name) {
  const ext = extOf(name).slice(1).toUpperCase() || "FILE";
  const kind = ext === "GH" ? "Grasshopper file" : `${ext} file`;
  return `\n<a class="file-card" href="${href}" download><span class="file-ext">${ext}</span><span class="file-name"><strong>${escapeHtml(path.posix.basename(name))}</strong><small>${kind} · download</small></span></a>\n`;
}

// An example's "Try it", when a <name>-try.json sits beside its .gh (Alpaca4d's Tools/TryIt/bake.sh
// writes it): the website's viewer (assets/site/try-it.js), under the .gh's card.
function tryIt(ghUrl) {
  const m = ghUrl.match(/\/doc\/(.+)\.gh$/);
  if (!m) return "";
  const rel = decodeURIComponent(m[1]) + "-try.json";
  if (!fs.existsSync(path.join(DOC, rel))) return "";
  return `\n<div class="try-section"><p class="try-section-title"><strong>Try it</strong> · drag to turn, Ctrl/⌘ + scroll to zoom</p><div class="try" data-src="${toUrl(rel, true)}"></div></div>\n`;
}

const hintKind = { info: "info", success: "tip", warning: "warning", danger: "danger" };

// GitBook's {% tabs %}, made a card: a tab's title is split at " · " into parts, and each part has
// its row of pills, "Mac, Intel · Without Rhino" one pill in each of two rows. A part that names a
// computer is keyed as the theme keys it (.vitepress/theme/index.js): the theme opens the reader's
// own computer, and what they pick in one card every card shows. A tab for "Mac" is for either
// Mac, and is not given a pill of its own beside an "Apple chip" and an "Intel" one.
const computer = (label) =>
  /windows/i.test(label) ? "windows" : /intel/i.test(label) ? "mac-intel" : /apple/i.test(label) ? "mac-arm"
    : /\bmac(os)?\b/i.test(label) ? "mac" : /linux/i.test(label) ? "linux" : null;
const tabKey = (label) => computer(label) || label.toLowerCase().replace(/[^a-z0-9]+/g, "-").replace(/^-|-$/g, "");

function tabsCard(inner) {
  const tabs = [...inner.matchAll(/\{%\s*tab\s+title="([^"]*)"\s*%\}([\s\S]*?)\{%\s*endtab\s*%\}/g)]
    .map(([, title, body]) => ({ parts: title.split(" · ").map((s) => s.trim()), body: body.replace(/^\n+|\s+$/g, "") }));
  if (!tabs.length) return inner;
  const rows = [];
  for (const t of tabs) t.parts.forEach((p, i) => { rows[i] ??= []; if (!rows[i].includes(p)) rows[i].push(p); });
  // Under the pills, when a card tells an Intel Mac from one with an Apple chip: how to know which.
  let hint = "";
  const heads = rows.map((labels) => {
    const os = labels.some(computer);
    const specific = labels.some((l) => /^mac-/.test(computer(l) || ""));
    const shown = labels.filter((l) => !(specific && computer(l) === "mac"));
    const family = os ? "os" : labels.map(tabKey).sort().join("+");
    const first = tabs[0].parts[rows.indexOf(labels)];
    const pills = shown.map((l) => `<button type="button" role="tab"${l === first ? ' class="is-active"' : ""} data-tab-key="${tabKey(l)}">${escapeHtml(l)}</button>`).join("");
    if (os && shown.some((l) => computer(l) === "mac-arm") && shown.some((l) => computer(l) === "mac-intel"))
      hint = `<span class="tab-hint">Which Mac? Apple menu → About This Mac shows the chip.</span>`;
    return `<div class="tab-pills" role="tablist" data-tab-row data-family="${family}">${pills}</div>`;
  });
  const panels = tabs.map((t, i) =>
    `<div class="tab-panel${i ? "" : " is-active"}" data-keys="${rows.map((_, r) => tabKey(t.parts[r] || "")).join("|")}">\n\n${t.body}\n\n</div>`);
  return `\n<div class="tab-card">\n<div class="tab-card-head">${heads.join("")}${hint}</div>\n${panels.join("\n")}\n</div>\n`;
}

function convert(text, rel) {
  const dir = path.posix.dirname(rel.split(path.sep).join("/"));
  let front = "";
  let body = text.replace(/\r\n/g, "\n");
  let description = null;
  const fm = body.match(/^---\n([\s\S]*?)\n---\n?/);
  if (fm) {
    front = fm[0];
    body = body.slice(fm[0].length);
    const d = fm[1].match(/^description:\s*(.+)$/m);
    if (d) description = d[1].trim().replace(/^(['"])(.*)\1$/, "$2");
  }

  body = componentCards(inlineMath(body), rel)
    .replace(/\{%\s*tabs\s*%\}([\s\S]*?)\{%\s*endtabs\s*%\}/g, (_, inner) => tabsCard(inner))
    .replace(/\{%\s*hint\s+style="(\w+)"\s*%\}/g, (_, s) => `\n::: ${hintKind[s] || "info"}\n`)
    .replace(/\{%\s*endhint\s*%\}/g, "\n:::\n")
    .replace(/\{%\s*file\s+src="([^"]+)"\s*%\}(?:[\s\S]*?\{%\s*endfile\s*%\})?/g, (_, src) => fileCard(assetUrl(dir, src, true), src))
    // An example's Grasshopper file, linked alone on its line, gets the same download card.
    .replace(/^\[[^\]]*\]\((https?:\/\/[^)\s]+\.gh)\)\s*$/gm, (_, url) => fileCard(url, decodeURIComponent(url.split("/").pop())) + tryIt(url))
    .replace(/\b(src|href)="([^"]+)"/g, (all, attr, url) => {
      if (isAsset(url)) return `${attr}="${assetUrl(dir, url, attr === "href")}"`;
      // A page linked from HTML in a page: VitePress leaves its .md as it is.
      if (attr === "href" && isPage(url)) return `href="${url.replace(/(^|\/)README\.md(?=$|#)/, "$1index.md").replace(/\.md(?=$|#)/, ".html")}"`;
      return all;
    })
    .replace(/(!?)\[([^\]]*)\]\(([^)\s]+)((?:\s+"[^"]*")?)\)/g, (all, bang, label, url, title) => {
      if (isAsset(url)) {
        return bang
          ? `![${label}](${assetUrl(dir, url, false)}${title})`
          : `<a href="${assetUrl(dir, url, true)}" download>${label}</a>`;
      }
      if (isPage(url)) return `${bang}[${label}](${url.replace(/README\.md(?=$|#)/, "index.md")}${title})`;
      return all;
    });

  if (description) body = body.replace(/^(# .+)$/m, `$1\n\n<p class="page-lead">${escapeHtml(description)}</p>\n`);
  if (rel === "README.md") body = body.replace(/^\*\*Disclaimer\*\*/m, welcomeCards + "\n**Disclaimer**");
  return front + body;
}

// Where to go first, on the welcome page: installing, then the four kinds of page - lessons to
// learn by doing, how-to guides for one task, the reference, and the concepts behind it.
const welcomeCards = `
<div class="doc-cards">
  <a class="doc-card" style="--c: var(--green)" href="${BASE}installation.html"><strong>🧠 Install</strong><span>From Rhino's Package Manager, on Rhino 7, 8 and 9.</span></a>
  <a class="doc-card" style="--c: var(--blue)" href="${BASE}setup.html"><strong>⚙️ Set up OpenSees</strong><span>Point Alpaca4d at the solver, once.</span></a>
</div>
<div class="doc-cards four">
  <a class="doc-card" style="--c: var(--orange)" href="${BASE}learn/index.html"><strong>🏝️ Learn</strong><span>Lessons that build a structure each, from a plank to a bridge. Start here if you are new.</span></a>
  <a class="doc-card" style="--c: var(--purple)" href="${BASE}how-to/index.html"><strong>🧭 How-to</strong><span>One task each: a skewed support, a steel check, the results you need.</span></a>
  <a class="doc-card" style="--c: var(--blue)" href="${BASE}basics/materials/index.html"><strong>📖 Reference</strong><span>Every component, its inputs and outputs, tab by tab, from materials to optimisation.</span></a>
  <a class="doc-card" style="--c: var(--green)" href="${BASE}concepts/index.html"><strong>💡 Concepts</strong><span>The ideas behind them: how a model is built, axes and units, which element.</span></a>
</div>

Learn by example? The [examples](https://alpaca4d.github.io/examples/) are on the website: Grasshopper files to open, run and take apart.
`;

// The sidebar groups that start folded.
const FOLDED = /^(basics|reference|references|about|benchmarks?)$/i;

// SUMMARY.md: "## Group" starts a sidebar group, "* [Title](page.md)" an item, nested by indent.
function sidebarFrom(summary) {
  const link = (p) => "/" + p.replace(/(^|\/)README\.md$/, "$1").replace(/\.md$/, "");
  const groups = [{ text: "", items: [] }];
  let stack = [{ indent: -1, items: groups[0].items }];
  for (const line of summary.split("\n")) {
    const h = line.match(/^##\s+(.+)/);
    if (h) {
      const t = h[1].trim();
      groups.push({ text: t.charAt(0) + t.slice(1).toLowerCase(), items: [] });
      stack = [{ indent: -1, items: groups.at(-1).items }];
      continue;
    }
    const it = line.match(/^(\s*)\*\s+\[(.+?)\]\((.+?)\)/);
    if (!it) continue;
    const indent = it[1].length;
    while (stack.length > 1 && stack.at(-1).indent >= indent) stack.pop();
    const item = { text: it[2], link: link(it[3]), items: [] };
    stack.at(-1).items.push(item);
    stack.push({ indent, items: item.items });
  }
  // A page with pages under it folds them away, until a click or one of them being read opens it.
  const tidy = (items) => items.map((i) => (i.items.length ? { ...i, collapsed: true, items: tidy(i.items) } : { text: i.text, link: i.link }));
  // Every group with a title folds away with a click on it; the long ones start folded, and
  // VitePress opens the one holding the page being read.
  return groups.filter((g) => g.items.length).map((g) => ({ ...(g.text ? { text: g.text, collapsed: FOLDED.test(g.text) } : {}), items: tidy(g.items) }));
}

// ---- Run ----
fs.rmSync(OUT, { recursive: true, force: true });
await initCards(OUT, BASE, DOC);
let pages = 0;
let files = 0;
const walk = (dir) => {
  for (const e of fs.readdirSync(dir, { withFileTypes: true })) {
    if (e.name.startsWith(".") && e.name !== ".gitbook") continue;
    if (e.name === ".DS_Store") continue;
    const abs = path.join(dir, e.name);
    const rel = path.relative(DOC, abs);
    if (e.isDirectory()) { walk(abs); continue; }
    if (rel === "SUMMARY.md") continue;
    if (e.name.endsWith(".md")) {
      const outRel = rel.replace(/(^|[\\/])README\.md$/, "$1index.md");
      fs.mkdirSync(path.dirname(path.join(OUT, outRel)), { recursive: true });
      fs.writeFileSync(path.join(OUT, outRel), convert(fs.readFileSync(abs, "utf8"), rel));
      pages++;
    } else {
      const dest = path.join(PUBLIC, publicPath(rel));
      fs.mkdirSync(path.dirname(dest), { recursive: true });
      fs.copyFileSync(abs, dest);
      files++;
    }
  }
};
walk(DOC);

// The theme's own pictures.
fs.cpSync(path.join(site, "brand"), PUBLIC, { recursive: true });

const components = writeComponentLinks(DOC, PUBLIC, BASE);

const sidebar = sidebarFrom(fs.readFileSync(path.join(DOC, "SUMMARY.md"), "utf8"));
fs.writeFileSync(path.join(site, ".vitepress", "sidebar.generated.mjs"), "export default " + JSON.stringify(sidebar, null, 2) + ";\n");

console.log(`sync: ${pages} pages, ${files} files from ${path.relative(process.cwd(), DOC) || DOC}, ${components} components' pages in component.html`);
if (missing.length) console.log(`sync: ${missing.length} links to files that do not exist:\n  ` + missing.join("\n  "));
