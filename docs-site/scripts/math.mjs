// GitBook's inline formulas, $$x$$ within a line, become MathJax's $x$; a formula on lines of its
// own stays $$...$$, shown on its own. Used for the docs (sync.mjs) and the examples (examples.mjs),
// which both write every formula as $$...$$.

export function inlineMath(body) {
  let fence = false;
  return body.split("\n").map((line) => {
    if (/^\s*(```|~~~)/.test(line)) fence = !fence;
    if (fence || !line.includes("$$") || /^\s*\$\$.*\$\$\s*$|^\s*\$\$\s*$/.test(line)) return line;
    // Outside code spans only.
    return line.split(/(`[^`]*`)/).map((part) => (part.startsWith("`") ? part : part.replace(/\$\$([^$]+?)\$\$/g, (_, m) => `$${m.trim()}$`))).join("");
  }).join("\n");
}
