// The API reference at /api/: reads api.json, which Alpaca4d's Tools/ApiDocs writes from the code,
// and draws the page the address after the # names. Routes: '' the overview, 'ns-…' a namespace,
// a type's route, or a type's route + '--' + a member's name. The same reference as the one
// Tools/ApiDocs serves on its own, in the website's look; the code's file paths are left out.
{
  const $ = (id) => document.getElementById(id);
  const esc = (s) => String(s).replace(/[&<>"']/g, (c) => ({ "&": "&amp;", "<": "&lt;", ">": "&gt;", '"': "&quot;", "'": "&#39;" }[c]));
  const LETTER = { class: "C", record: "R", struct: "S", interface: "I", enum: "E", delegate: "D", method: "M", ctor: "M", operator: "O", property: "P", field: "F", value: "V", event: "E" };
  const KIND = { class: "class", record: "record", struct: "struct", interface: "interface", enum: "enum", delegate: "delegate", method: "method", ctor: "constructor", operator: "operator", property: "property", field: "field", value: "enum value", event: "event" };
  const SECTIONS = [["ctor", "Constructors"], ["property", "Properties"], ["method", "Methods"], ["operator", "Operators"], ["field", "Fields"], ["event", "Events"], ["value", "Values"]];
  const TYPE_GROUPS = [[["class", "record"], "Classes"], [["struct"], "Structs"], [["interface"], "Interfaces"], [["enum"], "Enums"], [["delegate"], "Delegates"]];
  const FUNCTIONS = "T:Alpaca4d.Components";
  const STARTS = ["T:Alpaca4d.Components", "T:Alpaca4d.Model", "T:Alpaca4d.Settings", "T:Alpaca4d.AlpacaException", "T:Alpaca4d.Geometry.Point3", "T:Alpaca4d.Geometry.Mesh3"];
  const reduceMotion = matchMedia("(prefers-reduced-motion: reduce)").matches;

  let meta = null, types = [];
  const byRoute = new Map(), byId = new Map(), derived = new Map(), implementers = new Map(), index = [], expanded = new Set();

  // ---------------------------------------------------------------------------------------------
  // Drawing pieces

  const badge = (k) => `<span class="api-kb ${esc(k)}" title="${esc(KIND[k] || k)}">${LETTER[k] || "?"}</span>`;
  const plain = (tokens) => (tokens || []).map((t) => (typeof t === "string" ? t : t.t)).join("");
  const link = (r, text) => (r && byRoute.has(r) ? `<a href="#${esc(r)}">${text}</a>` : text);
  const sig = (tokens) => (tokens || []).map((t) => (typeof t === "string" ? esc(t) : link(t.r, esc(t.t)))).join("");
  // Nodes as plain text, where a link would sit inside another.
  const text = (list) => (list || []).map((n) => (typeof n === "string" ? n : n.t || n.c || n.p || (n.b ? text(n.b) : ""))).join("");
  const safeUrl = (u) => (/^https?:\/\//i.test(u || "") ? esc(u) : "#");
  const none = '<span class="api-none">No summary</span>';
  // C# coloured as an editor colours it: comments, strings, numbers, keywords, types, calls and named
  // arguments. A word is a type after new, or when it names a type of the reference or of .NET and is
  // not called; it is an argument's name when a colon follows it inside a call.
  const KEYWORDS = new Set(("abstract as async await base bool break byte case catch char checked class const continue decimal default " +
    "delegate do double dynamic else enum event explicit extern false finally fixed float for foreach get goto if implicit in init int " +
    "interface internal is lock long nameof namespace new null object operator out override params private protected public readonly record " +
    "ref return sbyte sealed set short sizeof stackalloc static string struct switch this throw true try typeof uint ulong unchecked unsafe " +
    "ushort using var virtual void volatile when where while yield").split(" "));
  const typeNames = new Set(["Action", "Array", "Console", "CultureInfo", "DateTime", "Dictionary", "Directory", "Enumerable", "Exception",
    "File", "Func", "Guid", "HashSet", "ICollection", "IEnumerable", "IList", "IReadOnlyList", "List", "Math", "Path", "String",
    "StringBuilder", "Task", "TimeSpan", "Tuple"]);
  const CS = /(\/\/[^\n]*|\/\*[\s\S]*?\*\/)|(\$?@"(?:[^"]|"")*"|\$?"(?:[^"\\\n]|\\.)*"|'(?:[^'\\\n]|\\.)+')|(\b0x[\da-fA-F_]+\b|\b\d[\d_]*(?:\.\d+)?(?:[eE][+-]?\d+)?[fFdDmMuUlL]?\b)|(@?[A-Za-z_]\w*)/g;
  const CALLED = /\s*\(/y, NAMED = /\s*:(?!:)/y;
  const span = (cls, html) => `<span class="cs-${cls}">${html}</span>`;
  function cs(src) {
    let out = "", at = 0, prev = "";
    for (const m of src.matchAll(CS)) {
      const gap = src.slice(at, m.index);
      out += esc(gap);
      if (/\S/.test(gap)) prev = "";
      at = m.index + m[0].length;
      const w = m[0];
      if (m[1]) { out += span("co", esc(w)); continue; }
      if (m[2]) { out += span("st", esc(w)); continue; }
      if (m[3]) { out += span("nu", esc(w)); continue; }
      CALLED.lastIndex = at;
      const called = CALLED.test(src), member = /\.$/.test(gap);
      NAMED.lastIndex = at;
      if (KEYWORDS.has(w)) out += span("kw", w);
      else if (/[(,]\s*$/.test(gap) && NAMED.test(src)) out += span("pa", w);
      else if (prev === "new" || (!called && !member && typeNames.has(w))) out += span("ty", w);
      else if (called) out += span("fn", w);
      else out += w;
      prev = w;
    }
    return out + esc(src.slice(at));
  }
  // A signature in a code block: its words coloured, its types linked.
  const typeRef = (t) => link(t.r, span("ty", esc(t.t)));
  const sigCode = (tokens) => (tokens || []).map((t) => (typeof t === "string" ? cs(t) : typeRef(t))).join("");

  // A block of several lines scrolls sideways; a one-line signature wraps.
  const codeBlock = (html, block) => `<div class="api-code"><pre${block || html.includes("\n") ? ' class="api-block"' : ""}>${html}</pre><button class="api-copy" type="button">Copy</button></div>`;

  function inline(n) {
    if (n.a !== undefined) return `<a href="${safeUrl(n.a)}" target="_blank" rel="noopener">${esc(n.t || n.a)}</a>`;
    if (n.c !== undefined) return `<code>${esc(n.c)}</code>`;
    if (n.p !== undefined) return `<span class="api-param">${esc(n.p)}</span>`;
    if (n.b !== undefined) return `<b>${doc(n.b, true)}</b>`;
    if (n.t !== undefined) return link(n.r, `<code>${esc(n.t)}</code>`);
    return "";
  }

  // XML documentation as nodes: text, links, code, paragraphs and lists.
  function doc(list, flat) {
    if (!list || !list.length) return "";
    let html = "", run = "";
    const flush = () => { if (run.trim()) html += flat ? run : `<p>${run}</p>`; run = ""; };
    for (const n of list) {
      if (typeof n === "string") { run += esc(n); continue; }
      if (n.pre !== undefined) { flush(); html += codeBlock(cs(n.pre), true); continue; }
      if (n.para) { flush(); html += flat ? " " + doc(n.para, true) : `<p>${doc(n.para, true)}</p>`; continue; }
      if (n.ul || n.ol) {
        flush();
        const tag = n.ul ? "ul" : "ol";
        html += `<${tag}>${(n.ul || n.ol).map((item) => `<li>${doc(item, true)}</li>`).join("")}</${tag}>`;
        continue;
      }
      run += inline(n);
    }
    flush();
    return html;
  }

  // A long signature with a parameter a line, as an IDE shows it.
  function pretty(tokens, kind) {
    if (plain(tokens).length <= 84 || kind === "operator") return sigCode(tokens);
    let depth = 0, quoted = false, out = "";
    for (const t of tokens) {
      if (typeof t !== "string") { out += typeRef(t); continue; }
      let s = "";
      for (const ch of t) {
        if (quoted) { s += ch; if (ch === '"') quoted = false; continue; }
        if (ch === '"') { quoted = true; s += ch; continue; }
        if (ch === "(") { depth++; s += ch; if (depth === 1) s += "\n    "; continue; }
        if (ch === ")") { if (depth === 1) s += "\n"; depth--; s += ch; continue; }
        if (ch === "<" || ch === "[") depth++;
        if (ch === ">" || ch === "]") depth--;
        if (ch === "," && depth === 1) { s += ",\n   "; continue; }
        s += ch;
      }
      out += cs(s);
    }
    return out;
  }

  const crumbs = (parts) => `<nav class="api-crumbs" aria-label="Path"><a href="#">Alpaca4d.Core</a>${parts.map((p) => `<span>${p}</span>`).join("")}</nav>`;
  const nsLink = (ns) => `<a href="#ns-${esc(ns.replace(/[^A-Za-z0-9]+/g, "-"))}">${esc(ns)}</a>`;
  // The line a function is written on, which orders its tab: run.sh --website writes only the line.
  const lineOf = (m) => m.line || +((m.file || "").split(":")[1] || 0);
  const documented = (x) => !!(x.doc && x.doc.summary);
  const kindLabel = (k) => `<span class="api-kind">${esc(KIND[k] || k)}</span>`;

  // A type's example, under its summary: what it is, in a few lines a program would write. Every
  // example is written after using static Alpaca4d.Components, and may take model and solved as given,
  // as Alpaca4d.Test/DocExamples compiles and runs them.
  function example(nodes) {
    if (!nodes || !nodes.length) return "";
    const given = /\b(model|solved)\b/.test(text(nodes) + nodes.map((n) => n.pre || "").join(""))
      ? ", with <code>model</code>, an assembled model, and <code>solved</code>, the same model analysed" : "";
    return `<section class="api-example" aria-label="Example">
        <div class="api-example-head"><b>Example</b><small>After <code>using static Alpaca4d.Components;</code>${given}.</small></div>
        <div class="api-doc">${doc(nodes)}</div>
      </section>`;
  }

  // A function's call with every input named: those it needs as the reader's own variables (myLoads),
  // the optional ones at their defaults. What it gives back is named after the function, or model.
  // An input whose type tells one overload from another is the reader's too: null would not choose.
  // An input named as a keyword is written with @ (@checked); contextual keywords need none.
  const CONTEXTUAL = new Set("async await dynamic get init nameof record set var when where yield".split(" "));
  const argName = (n) => (KEYWORDS.has(n) && !CONTEXTUAL.has(n) ? "@" + n : n);
  const camel = (s) => s.replace(/^[A-Z]+(?=[A-Z][a-z])|^[A-Z]+(?![a-z])|^[A-Z]/, (x) => x.toLowerCase());
  function callOf(m, overloads) {
    const returns = plain(m.returns);
    const head = (returns && returns !== "void" ? `var ${returns === "Model" ? "model" : camel(m.name)} = ` : "") + m.name + "(";
    const ps = m.params || [];
    const chooses = (p) => (overloads || []).some((o) => o !== m && (o.params || []).some((q) => q.name === p.name && plain(q.type) !== plain(p.type)));
    const arg = (p) => (p.default !== undefined && !chooses(p) ? p.default : "my" + p.name[0].toUpperCase() + p.name.slice(1));
    const one = head + ps.map((p) => `${argName(p.name)}: ${arg(p)}`).join(", ") + ");";
    if (ps.length <= 1 && one.length <= 72) return one;
    const width = Math.max(...ps.map((p) => argName(p.name).length)) + 1;
    return head + "\n" + ps.map((p) => `    ${(argName(p.name) + ":").padEnd(width)} ${arg(p)}`).join(",\n") + ");";
  }
  const call = (m, overloads) => `<section class="api-example api-call" aria-label="Call">
        <div class="api-example-head"><b>Call</b><small>Every input by name: yours where it needs one, the default where it has one.</small></div>
        ${codeBlock(cs(callOf(m, overloads)), true)}
      </section>`;

  function flags(t, m) {
    const list = [];
    if (m.static && !t.static && m.kind !== "operator" && m.kind !== "value") list.push('<span class="api-flag" title="static">static</span>');
    if (m.extension) list.push('<span class="api-flag" title="extension method">ext</span>');
    if (m.obsolete) list.push(`<span class="api-flag api-ob" title="${esc(m.obsolete)}">obsolete</span>`);
    return list.length ? `<span class="api-flags">${list.join("")}</span>` : "";
  }

  // One row of a type's member table: name, its parameters and what it gives back, and its first sentence.
  function memberRow(t, m, withComponent) {
    let shape = "";
    if (m.kind === "method" || m.kind === "operator") shape = `(${(m.params || []).map((p) => esc(p.name)).join(", ")})${m.returns ? " → " + esc(plain(m.returns)) : ""}`;
    else if (m.kind === "ctor") shape = `(${(m.params || []).map((p) => esc(p.name)).join(", ")})`;
    else if (m.returns) shape = esc(plain(m.returns));
    const name = `<a href="#${esc(m.route)}">${esc(m.name)}</a>${flags(t, m)}${shape ? `<span class="api-args">${shape}</span>` : ""}`;
    const brief = m.doc && m.doc.brief && m.doc.brief.length ? doc(m.doc.brief, true) : none;
    if (m.kind === "value") return `<tr><td class="api-name">${name}</td><td><code>${esc(m.value)}</code></td><td>${documented(m) ? brief : ""}</td></tr>`;
    const component = withComponent ? `<td class="api-comp">${m.component ? esc(m.component) + (m.variant ? `<small>${esc(m.variant)}</small>` : "") : ""}</td>` : "";
    return `<tr><td class="api-name">${name}</td>${component}<td>${brief}</td></tr>`;
  }

  const table = (heads, rows, cls) => `<div class="api-scroll"><table class="${cls || ""}"><thead><tr>${heads.map((h) => `<th>${h}</th>`).join("")}</tr></thead><tbody>${rows}</tbody></table></div>`;
  const typeRows = (list) => list.map((t) => `<tr><td class="api-name">${badge(t.kind)}<a href="#${esc(t.route)}">${esc(t.name)}</a>${t.obsolete ? '<span class="api-flags"><span class="api-flag api-ob">obsolete</span></span>' : ""}</td><td>${t.doc && t.doc.brief ? doc(t.doc.brief, true) : none}</td></tr>`).join("");
  const typesIn = (ns) => types.filter((t) => t.ns === ns);

  // ---------------------------------------------------------------------------------------------
  // Pages

  function home() {
    const starts = STARTS.map((id) => byId.get(id)).filter(Boolean).map((t) =>
      `<a href="#${esc(t.route)}"><b>${badge(t.kind)}${esc(t.name)}</b><span>${t.doc && t.doc.brief ? esc(text(t.doc.brief)) : none}</span></a>`).join("");
    const nsRows = meta.namespaces.map((ns) => {
      const list = typesIn(ns.name);
      return `<tr><td class="api-name"><a href="#${esc(ns.route)}">${esc(ns.name)}</a></td><td>${list.length}</td><td>${ns.text ? esc(ns.text) : ""}</td></tr>`;
    }).join("");
    const asm = meta.assemblies.map((a) => `${esc(a.name)} (${esc((a.framework || "").replace(".NETStandard,Version=v", "netstandard"))}, ${a.types} types)`).join(" and ");

    return `
      <h2 class="api-first">Start with</h2>
      <div class="api-starts">${starts}</div>
      <h2>Namespaces</h2>
      ${table(["Namespace", "Types", "What is there"], nsRows, "api-stack")}
      <p class="api-note">From ${asm}, version ${esc(meta.version || "")}, written on ${esc(meta.generated)}.</p>`;
  }

  function namespacePage(ns) {
    const list = typesIn(ns.name);
    const groups = TYPE_GROUPS.map(([kinds, title]) => {
      const of = list.filter((t) => kinds.includes(t.kind));
      return of.length ? `<h2>${title}</h2>${table(["Name", "Description"], typeRows(of))}` : "";
    }).join("");
    return `${crumbs([esc(ns.name)])}
      <h1>${esc(ns.name)}${kindLabel("namespace")}</h1>
      ${ns.text ? `<p class="api-intro">${esc(ns.text)}</p>` : ""}
      <div class="api-pills"><span class="api-pill"><b>${list.length}</b> types</span></div>
      ${groups}`;
  }

  function typePage(t) {
    const members = t.members || [];
    const facts = [];
    facts.push(["Namespace", nsLink(t.ns)]);
    facts.push(["Assembly", `${esc(t.asm)}.dll`]);
    if (t.nested && byRoute.has(t.nested)) facts.push(["Nested in", link(t.nested, esc(byRoute.get(t.nested).t.name))]);
    if (t.base) facts.push(["Inheritance", `<span class="api-chain">${t.base.map((b) => `<span>${sig(b)}</span>`).join("")}<span><b>${esc(t.name)}</b></span></span>`]);
    const below = derived.get(t.route);
    if (below) facts.push(["Derived", below.map((d) => link(d.route, esc(d.name))).join(", ")]);
    if (t.ifaces) facts.push(["Implements", t.ifaces.map(sig).join(", ")]);
    const by = implementers.get(t.route);
    if (by) facts.push(["Implemented by", by.map((d) => link(d.route, esc(d.name))).join(", ")]);

    const head = `${crumbs([nsLink(t.ns), esc(t.name)])}
      <h1>${esc(t.name)}${kindLabel(t.kind)}</h1>
      ${t.obsolete ? `<div class="api-pills"><span class="api-pill api-warn">Obsolete: ${esc(t.obsolete)}</span></div>` : ""}
      <div class="api-doc api-intro">${t.doc && t.doc.summary ? doc(t.doc.summary) : none}</div>
      ${example(t.doc && t.doc.example)}
      ${codeBlock(sigCode(t.decl))}
      <dl class="api-meta">${facts.map(([k, v]) => `<dt>${k}</dt><dd>${v}</dd>`).join("")}</dl>
      ${t.doc && t.doc.remarks ? `<h2>Remarks</h2><div class="api-doc">${doc(t.doc.remarks)}</div>` : ""}
`;

    if (t.id === FUNCTIONS) return head + functionsTables(t);

    const sections = SECTIONS.map(([kind, title]) => {
      const of = members.filter((m) => m.kind === kind);
      if (!of.length) return "";
      if (kind !== "value") of.sort((a, b) => a.name.localeCompare(b.name) || (a.params || []).length - (b.params || []).length);
      const heads = kind === "value" ? ["Name", "Value", "Description"] : ["Name", "Description"];
      return `<h2>${title}</h2>${table(heads, of.map((m) => memberRow(t, m)).join(""))}`;
    }).join("");
    const nested = types.filter((x) => x.nested === t.route);
    return head + sections + (nested.length ? `<h2>Nested types</h2>${table(["Name", "Description"], typeRows(nested))}` : "") + inherited(t);
  }

  // The Components class: its functions by Grasshopper tab, in the order they are written, beside their components.
  function functionsTables(t) {
    const groups = meta.groups.map((title, i) => ({ title, id: "api-g" + i, list: t.members.filter((m) => m.group === i) }));
    const rest = t.members.filter((m) => m.group === undefined);
    if (rest.length) groups.push({ title: "Other", id: "api-gx", list: rest });
    const shown = groups.filter((g) => g.list.length);
    const jump = `<nav class="api-jump" aria-label="Tabs">${shown.map((g) => `<a href="#${esc(t.route)}" data-to="${g.id}">${esc(g.title)} <small>${g.list.length}</small></a>`).join("")}</nav>`;
    return `<h2>Functions by tab</h2>
      <p class="api-doc">Each function is named as its component is, and takes the component's inputs in their order. The component column is read from the start of each summary.</p>
      ${jump}
      ${shown.map((g) => {
        const list = g.list.slice().sort((a, b) => lineOf(a) - lineOf(b));
        return `<h3 id="${g.id}">${esc(g.title)}</h3>${table(["Function", "Component", "Description"], list.map((m) => memberRow(t, m, true)).join(""))}`;
      }).join("")}`;
  }

  // What a type has from its bases in this library, by name.
  function inherited(t) {
    const chain = (t.base || []).map((b) => (b.find((x) => typeof x !== "string") || {}).r).filter((r) => r && byRoute.has(r)).reverse();
    const own = new Set((t.members || []).map((m) => m.name));
    const parts = chain.map((r) => {
      const b = byRoute.get(r).t;
      const seen = new Set();
      const list = (b.members || []).filter((m) => m.kind !== "ctor" && !own.has(m.name) && !seen.has(m.name) && seen.add(m.name));
      return list.length ? `<p><b>From ${link(b.route, esc(b.name))}:</b> ${list.map((m) => link(m.route, esc(m.name))).join(", ")}</p>` : "";
    }).join("");
    return parts ? `<h2>Inherited members</h2><div class="api-doc">${parts}</div>` : "";
  }

  function memberPage(t, ms) {
    const m0 = ms[0];
    const title = m0.kind === "ctor" ? `${t.name} constructor` : `${t.name}.${m0.name}`;
    const pills = [];
    if (m0.component) pills.push(`<span class="api-pill">Component <b>${esc(m0.component)}</b>${m0.variant ? ` · ${esc(m0.variant)}` : ""}</span>`);
    if (ms.length > 1) pills.push(`<span class="api-pill"><b>${ms.length}</b> overloads</span>`);
    if (m0.static && !t.static) pills.push('<span class="api-pill">static</span>');
    if (m0.extension) pills.push('<span class="api-pill">extension method</span>');

    const body = ms.map((m, i) => {
      const d = m.doc || {};
      const params = m.params ? `<h3>Parameters</h3><ul class="api-params">${m.params.map((p) => `
          <li><div class="api-pn">${esc(p.name)}<span class="api-pt">${p.modifier ? esc(p.modifier) + " " : ""}${sig(p.type)}</span></div>
          <div class="api-pd">${p.doc ? doc(p.doc, true) : ""}${p.default !== undefined ? `<div class="api-def">Default: <code>${esc(p.default)}</code></div>` : ""}</div></li>`).join("")}</ul>` : "";
      const isValue = m.kind === "property" || m.kind === "field";
      const returns = m.returns && m.kind !== "ctor" ? `<h3>${isValue ? "Value" : "Returns"}</h3><p>${sig(m.returns)}${d.returns || d.value ? ": " + doc(d.returns || d.value, true) : ""}</p>` : "";
      const exceptions = d.exceptions ? `<h3>Exceptions</h3><ul class="api-params">${d.exceptions.map((e) => `<li><div class="api-pn">${inline(e.type)}</div><div class="api-pd">${doc(e.doc, true)}</div></li>`).join("")}</ul>` : "";
      return `<section class="api-overload" id="api-o${i + 1}">
          ${ms.length > 1 ? `<h3>${esc(m.name)}(${(m.params || []).map((p) => esc(plain(p.type))).join(", ")})</h3>` : ""}
          ${m.obsolete ? `<div class="api-pills"><span class="api-pill api-warn">Obsolete: ${esc(m.obsolete)}</span></div>` : ""}
          <div class="api-doc">${d.summary ? doc(d.summary) : none}</div>
          ${codeBlock(pretty(m.sig, m.kind))}
          ${t.id === FUNCTIONS && m.kind === "method" ? call(m, ms) : ""}
          ${params}${returns}${exceptions}
          ${d.remarks ? `<h3>Remarks</h3><div class="api-doc">${doc(d.remarks)}</div>` : ""}
          ${d.example ? `<h3>Example</h3><div class="api-doc">${doc(d.example)}</div>` : ""}
        </section>`;
    }).join("");

    return `${crumbs([nsLink(t.ns), link(t.route, esc(t.name)), esc(m0.kind === "ctor" ? "constructor" : m0.name)])}
      <h1>${esc(title)}${kindLabel(m0.kind)}</h1>
      ${pills.length ? `<div class="api-pills">${pills.join("")}</div>` : ""}
      ${body}`;
  }

  // ---------------------------------------------------------------------------------------------
  // The namespace tree

  const chevron = '<svg viewBox="0 0 16 16" aria-hidden="true"><path d="M6 3l5 5-5 5"/></svg>';

  function sidebar(current, ns) {
    if (ns) expanded.add(ns);
    const fn = byId.get(FUNCTIONS);
    let html = `<a href="#" class="${current ? "" : "on"}">Overview</a>`;
    if (fn) html += `<a href="#${esc(fn.route)}" class="${current === fn.route ? "on" : ""}">${badge("class")}Components</a>`;
    html += "<h2>Namespaces</h2>";
    for (const n of meta.namespaces) {
      const list = typesIn(n.name), open = expanded.has(n.name);
      html += `<button type="button" data-ns="${esc(n.name)}" aria-expanded="${open}">${chevron}<span class="api-sub">${esc(n.name)}</span><span class="api-count">${list.length}</span></button>`;
      if (open) {
        html += `<ul><li><a href="#${esc(n.route)}" class="${current === n.route ? "on" : ""}"><span class="api-sub">Overview</span></a></li>` +
          list.map((t) => `<li><a href="#${esc(t.route)}" class="${current === t.route ? "on" : ""}">${badge(t.kind)}<span class="api-sub">${esc(t.name)}</span></a></li>`).join("") + "</ul>";
      }
    }
    $("api-side").innerHTML = html;
    const on = $("api-side").querySelector("ul a.on");
    if (on) on.scrollIntoView({ block: "nearest" });
  }

  // ---------------------------------------------------------------------------------------------
  // Search over every type and member, by name and by component name

  function buildIndex() {
    for (const t of types) {
      index.push({ name: t.name, key: t.name.toLowerCase(), full: (t.ns + "." + t.name).toLowerCase(), route: t.route, kind: t.kind, where: t.ns, type: true });
      const seen = new Set();
      for (const m of t.members || []) {
        if (seen.has(m.route)) continue;
        seen.add(m.route);
        index.push({
          name: m.kind === "ctor" ? t.name + " constructor" : t.name + "." + m.name, key: m.name.toLowerCase(),
          full: (t.ns + "." + t.name + "." + m.name).toLowerCase(), route: m.route, kind: m.kind, where: t.ns,
          component: m.component ? m.component.toLowerCase().replace(/\s+/g, "") : "",
        });
      }
    }
  }

  function find(query) {
    const q = query.trim().toLowerCase().replace(/\s+/g, "");
    if (!q) return [];
    const hits = [];
    for (const e of index) {
      let s;
      if (e.key === q) s = 0;
      else if (e.component === q) s = 0.5;
      else if (e.key.startsWith(q)) s = 1;
      else if (e.component && e.component.startsWith(q)) s = 1.5;
      else if (e.key.includes(q)) s = 2;
      else if (e.full.includes(q)) s = 3;
      else continue;
      hits.push([s + (e.type ? 0 : 0.2), e]);
    }
    hits.sort((a, b) => a[0] - b[0] || a[1].name.length - b[1].name.length);
    return hits.slice(0, 60).map((h) => h[1]);
  }

  let picked = 0, found = [];
  function drawResults() {
    const box = $("api-results");
    if (!$("api-q").value.trim()) { box.hidden = true; return; }
    box.hidden = false;
    box.innerHTML = found.length
      ? found.map((e, i) => `<a href="#${esc(e.route)}" role="option" aria-selected="${i === picked}">${badge(e.kind)}<span>${esc(e.name)}</span><span class="api-where">${esc(e.where)}</span></a>`).join("")
      : "<p>Nothing by that name.</p>";
    const on = box.querySelector("[aria-selected=true]");
    if (on) on.scrollIntoView({ block: "nearest" });
  }
  const closeSearch = () => { $("api-results").hidden = true; };

  // ---------------------------------------------------------------------------------------------
  // Routing

  const setSide = (open) => {
    document.body.classList.toggle("api-open", open);
    $("api-menu").setAttribute("aria-expanded", String(open));
  };

  let first = true;
  function show() {
    const r = location.hash.slice(1);
    const hit = byRoute.get(r);
    let html, title = "", ns = null;
    if (!hit) html = home();
    else if (hit.kind === "ns") { html = namespacePage(hit.ns); ns = hit.ns.name; title = hit.ns.name; }
    else if (hit.kind === "type") { html = typePage(hit.t); ns = hit.t.ns; title = hit.t.name; }
    else { html = memberPage(hit.t, hit.ms); ns = hit.t.ns; title = hit.t.name + "." + hit.ms[0].name; }
    // The hero introduces the reference: on the overview only, so a type's page starts at its title.
    $("api-hero").hidden = !!hit;
    $("content").innerHTML = html;
    // A member's page lights its type in the tree, which lists types only.
    sidebar(!hit ? "" : hit.kind === "member" ? hit.t.route : r, ns);
    document.title = hit ? `${title} · Alpaca4d API reference` : "API reference · Alpaca4d";
    setSide(false);
    if (!first) window.scrollTo(0, 0);
    first = false;
  }

  function prepare(api) {
    meta = api.meta;
    types = api.types;
    for (const ns of meta.namespaces) byRoute.set(ns.route, { kind: "ns", ns });
    for (const t of types) {
      byRoute.set(t.route, { kind: "type", t });
      byId.set(t.id, t);
      typeNames.add(t.name.split(".").pop());
      for (const m of t.members || []) {
        const hit = byRoute.get(m.route);
        if (hit && hit.kind === "member") hit.ms.push(m);
        else byRoute.set(m.route, { kind: "member", t, ms: [m] });
      }
    }
    const add = (map, key, t) => { if (!map.has(key)) map.set(key, []); map.get(key).push(t); };
    for (const t of types) {
      const base = t.base && t.base[t.base.length - 1].find((x) => typeof x !== "string");
      if (base) add(derived, base.r, t);
      for (const i of t.ifaces || []) {
        const r = (i.find((x) => typeof x !== "string") || {}).r;
        if (r) add(implementers, r, t);
      }
    }
    buildIndex();
    $("api-ver").textContent = `Alpaca4d.Core ${meta.version}`;
    // The hero's sample: the code in the Components class's own summary.
    const fn = byId.get(FUNCTIONS);
    const sample = fn && fn.doc && fn.doc.summary ? fn.doc.summary.find((n) => n.pre !== undefined) : null;
    if (sample) {
      $("api-sample").querySelector("pre").innerHTML = cs(sample.pre);
      $("api-sample").hidden = false;
    }
  }

  async function load() {
    const response = await fetch("api.json");
    if (!response.ok) throw new Error("api.json: " + response.status);
    if (!response.body || !response.body.getReader) return response.json();
    const reader = response.body.getReader(), chunks = [];
    let got = 0;
    for (;;) {
      const { done, value } = await reader.read();
      if (done) break;
      chunks.push(value);
      got += value.length;
      $("api-loading").textContent = `Loading the reference… ${(got / 1048576).toFixed(1)} MB`;
    }
    return JSON.parse(await new Blob(chunks).text());
  }

  // ---------------------------------------------------------------------------------------------
  // Events

  const q = $("api-q");
  q.addEventListener("input", () => { found = find(q.value); picked = 0; drawResults(); });
  q.addEventListener("focus", () => { if (q.value.trim()) drawResults(); });
  q.addEventListener("keydown", (e) => {
    if (e.key === "ArrowDown") { picked = Math.min(picked + 1, found.length - 1); drawResults(); e.preventDefault(); }
    else if (e.key === "ArrowUp") { picked = Math.max(picked - 1, 0); drawResults(); e.preventDefault(); }
    else if (e.key === "Enter" && found[picked]) { location.hash = found[picked].route; closeSearch(); q.blur(); }
    else if (e.key === "Escape") { closeSearch(); q.blur(); }
  });
  $("api-results").addEventListener("click", (e) => { if (e.target.closest("a")) { closeSearch(); q.blur(); } });
  // The path as it was when the click began: the sidebar redraws itself on a click, which takes the
  // clicked button out of the page before this listener runs.
  const within = (e, selector) => e.composedPath().some((el) => el.matches && el.matches(selector));
  document.addEventListener("click", (e) => {
    if (!within(e, ".api-search")) closeSearch();
    // A click beside the open namespaces, on a narrow screen, closes them.
    if (document.body.classList.contains("api-open") && !within(e, ".api-side, .api-menu")) setSide(false);
  });
  document.addEventListener("keydown", (e) => {
    if (e.key === "/" && !/input|textarea|select/i.test(document.activeElement.tagName)) { e.preventDefault(); q.focus(); q.select(); }
    if (e.key === "Escape" && document.body.classList.contains("api-open")) setSide(false);
  });

  $("api-menu").addEventListener("click", () => setSide(!document.body.classList.contains("api-open")));

  $("api-side").addEventListener("click", (e) => {
    const button = e.target.closest("button[data-ns]");
    if (!button) return;
    const ns = button.dataset.ns;
    if (expanded.has(ns)) expanded.delete(ns); else expanded.add(ns);
    sidebar(location.hash.slice(1), null);
  });

  $("content").addEventListener("click", (e) => {
    const copy = e.target.closest(".api-copy");
    if (copy) {
      const code = copy.parentElement.querySelector("pre").textContent;
      navigator.clipboard.writeText(code).then(() => { copy.textContent = "Copied"; }, () => { copy.textContent = "Select it to copy"; });
      setTimeout(() => { copy.textContent = "Copy"; }, 1600);
      return;
    }
    const jump = e.target.closest("[data-to]");
    if (jump) {
      e.preventDefault();
      const target = document.getElementById(jump.dataset.to);
      if (target) target.scrollIntoView({ behavior: reduceMotion ? "auto" : "smooth" });
    }
  });

  window.addEventListener("hashchange", show);

  load().then((api) => { prepare(api); show(); }).catch((err) => {
    $("content").innerHTML = `<h1>Not loaded</h1><p>The reference could not be read from api.json (${esc(err.message)}).</p>`;
  });
}
