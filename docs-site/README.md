# Alpaca4d docs on VitePress

The Markdown pages in `../doc`, shown with the website's look, at <https://alpaca4d.github.io/docs/>.
`../doc` is only read: GitBook keeps syncing it as before.

```sh
npm install
npm run dev      # live preview at http://localhost:5173/docs/
npm run build    # static site in dist/, to be served at /docs/
```

Every push to main publishes the website and these docs together, built by
`.github/workflows/pages.yml`.

`npm run sync` (run by both) rebuilds `src/` from `../doc`: README.md becomes index.md,
`{% hint %}` and `{% file %}` become VitePress boxes and download cards, pictures and files go to
`src/public`, and SUMMARY.md becomes the sidebar. GitBook's `{% tabs %}` becomes a card with pills,
for steps that differ by computer: name a tab `Mac, Apple chip`, `Mac, Intel`, `Mac` (either one) or
`Windows`, and the card opens on the reader's computer. A title split at ` · ` gets a row of pills for
each part (`Windows · Without Rhino`). What a reader picks in one card, every card shows, on every
page, until they pick again (`.vitepress/theme/index.js`). A component's picture and its Inputs and
Outputs tables become one card (`scripts/cards.mjs`), and "Relation to OpenSees" folds away.
`component.html`, at /docs/component.html, is where a component's right-click Help in
Grasshopper goes, with the component's name and its switcher's type: it sends the reader to the page
whose title line names the component, on that type's tab (`scripts/component-links.mjs`). The
plugin knows only that address, so its links keep working when pages move.
Formulas are MathJax (`markdown-it-mathjax3`): GitBook's `$$...$$` on lines of its own is shown
on its own, and `$$x$$` within a line becomes `$x$`, inline (`scripts/math.mjs`, which the
examples use too). Write every formula and symbol that way, never as plain text. (`tslib` is listed only because npm
leaves it out otherwise: two packages share it, and the one it is filed under is for another platform.)
`src/`, `dist/` and the sidebar are generated and not committed.

## The examples

The examples are not in the docs: they are on the website, at <https://alpaca4d.github.io/examples/>,
one folder each in `../examples`. `npm run examples` (the last step of `npm run build`) writes the
gallery and a page per example into `dist-examples/`, in the website's look, with a small picture
for each card, and a page at each example's old address in the docs (`dist/examples/…`) that
sends the reader on. Each example is also a C# program: its page shows `<slug>.cs` and offers
`<slug>-csharp.zip`, both written by Alpaca4d's `Tools/ExamplesCSharp/export.py`. The workflow lays `dist-examples/` over `examples/` at /examples/. Each example page
draws its definition under its picture, zoomable, from the `<slug>-definition.json` beside its
`.gh` (`assets/site/gh-canvas.js`), which Alpaca4d's `Tools/GhCanvas/run.sh` reads from the `.gh`.

An example with a `<slug>-try.json` beside its `.gh` also gets a **Try it** section under its
picture, and a "Try it" tag on its card and picture: a 3D model the reader changes with a few inputs,
drawn by `assets/site/try-it.js` with the site's three.js. The JSON is the definition solved by
Alpaca4d and OpenSees beforehand for every setting of those inputs, written by Alpaca4d's
`Tools/TryIt/bake.sh` in a running Rhino. Nothing is solved in the browser or on a server.
An example on a component's page can get the same (none has one now): `sync.mjs` puts the viewer under its
`.gh` when a `<name>-try.json` sits beside it in `../doc`, and the theme loads it
(`.vitepress/theme/index.js`, with three.js and `assets/site/try-it.css` from `config.mjs`).

To preview the website, the docs and the examples together, build, then serve the repository at
`/` with `dist/` at `/docs/` and `dist-examples/` over `/examples/`.
