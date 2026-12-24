import DefaultTheme from "vitepress/theme";
import "./style.css";

export default {
  extends: DefaultTheme,
  enhanceApp({ router }) {
    if (typeof window === "undefined") return;

    // An example's "Try it": the website's viewer, loaded on a page that has one, started again after
    // each page change. Its address is built at run time so that Vite leaves it to the browser.
    const startTry = () => setTimeout(() => {
      if (!document.querySelector(".try[data-src]:not([data-started])")) return;
      if (window.alpacaTryIt) { window.alpacaTryIt(); return; }
      const viewer = ["", "assets", "site", "try-it.js?v=1"].join("/");
      import(/* @vite-ignore */ viewer).catch((error) => console.error(error));
    }, 0);
    // A component's right-click Help in Grasshopper comes here through component.html with the type
    // its switcher is set to, ?type=Elastic: its card opens on that type's tab. The tab named so, or
    // one whose name begins the type or is begun by it (a drop-down may shorten one: CentralDiff).
    const openType = () => setTimeout(() => {
      const type = new URLSearchParams(window.location.search).get("type");
      if (!type) return;
      const t = type.toLowerCase();
      document.querySelectorAll(".gh-group").forEach((group) => {
        const tabs = [...group.querySelectorAll("[data-gh-tab]")];
        const label = (b) => b.textContent.trim().toLowerCase();
        const tab = tabs.find((b) => label(b) === t) || tabs.find((b) => label(b).startsWith(t) || t.startsWith(label(b)));
        if (tab && !tab.classList.contains("is-active")) tab.click();
      });
    }, 0);

    // GitBook's tabs, as cards (scripts/sync.mjs): a row of pills for each part of the tabs' titles.
    // A card opens on the reader's computer, and what they pick in one card - an Intel Mac, Without
    // Rhino - every card shows, on this page and the next ones, until they pick again. A tab for
    // "Mac" is for either Mac. Each row's choice is kept under its family: "os" for the computer,
    // the keys of its pills for any other.
    const STORE = "alpaca4d-tabs";
    let chosen = {};
    try { chosen = JSON.parse(localStorage.getItem(STORE)) || {}; } catch (e) { /* none kept */ }
    const fits = (a, b) => a === b || (a === "mac" && b.startsWith("mac-")) || (b === "mac" && a.startsWith("mac-"));
    const platform = (navigator.userAgentData?.platform || navigator.platform || "").toLowerCase();
    // Safari says nothing of the chip, and most Macs now have an Apple one; Chrome and Edge say.
    let ownComputer = platform.includes("win") ? "windows" : platform.includes("mac") ? "mac-arm" : platform.includes("linux") ? "linux" : null;
    const wanted = (family) => chosen[family] ?? (family === "os" ? ownComputer : undefined);
    const showTabs = () => document.querySelectorAll(".tab-card").forEach((card) => {
      const rows = [...card.querySelectorAll("[data-tab-row]")];
      const want = rows.map((r) => wanted(r.dataset.family));
      // The row picked last counts for more than the others together, so a pick always shows.
      const weight = rows.map((r) => (r.dataset.family === chosen.last ? rows.length : 1));
      const score = (panel) => panel.dataset.keys.split("|").reduce((s, k, i) => s + (want[i] && fits(k, want[i]) ? weight[i] : 0), 0);
      const panels = [...card.querySelectorAll(":scope > .tab-panel")];
      const open = panels.reduce((best, p) => (score(p) > score(best) ? p : best), panels[0]);
      panels.forEach((p) => p.classList.toggle("is-active", p === open));
      const keys = open.dataset.keys.split("|");
      rows.forEach((row, i) => {
        const pills = [...row.querySelectorAll("[data-tab-key]")];
        const on = pills.find((b) => b.dataset.tabKey === want[i] && fits(b.dataset.tabKey, keys[i]))
          || pills.find((b) => b.dataset.tabKey === keys[i]) || pills.find((b) => fits(b.dataset.tabKey, keys[i]));
        pills.forEach((b) => { b.classList.toggle("is-active", b === on); b.setAttribute("aria-selected", b === on ? "true" : "false"); });
        if (row.dataset.family === "os" && on) card.dataset.os = on.dataset.tabKey;
      });
    });
    navigator.userAgentData?.getHighEntropyValues?.(["architecture"]).then((v) => {
      if (ownComputer === "mac-arm" && v.architecture === "x86") { ownComputer = "mac-intel"; showTabs(); }
    }).catch(() => {});
    document.addEventListener("click", (e) => {
      const pill = e.target.closest && e.target.closest(".tab-card [data-tab-key]");
      if (!pill) return;
      const card = pill.closest(".tab-card");
      const family = pill.closest("[data-tab-row]").dataset.family;
      const key = pill.dataset.tabKey;
      // "Mac" keeps the Mac already picked, Intel or Apple chip.
      chosen[family] = key === "mac" && (wanted(family) || "").startsWith("mac-") ? wanted(family) : key;
      chosen.last = family;
      try { localStorage.setItem(STORE, JSON.stringify(chosen)); } catch (e) { /* kept for this page only */ }
      // The cards above change height too: the one clicked stays where it was on the screen.
      const top = card.getBoundingClientRect().top;
      showTabs();
      window.scrollBy(0, card.getBoundingClientRect().top - top);
    });
    const startTabs = () => setTimeout(showTabs, 0);

    const before = router.onAfterRouteChanged;
    router.onAfterRouteChanged = (to) => { before?.(to); startTry(); openType(); startTabs(); };
    startTry();
    openType();
    startTabs();

    // Component cards: a switcher's tabs, each with its type's picture, and the picture with its
    // menus as placed or all open (a type drawn only one way keeps that one).
    document.addEventListener("click", (e) => {
      const tab = e.target.closest && e.target.closest("[data-gh-tab], [data-gh-pic]");
      if (!tab) return;
      const card = tab.closest(".gh-card");
      const show = (els, key, value) => els.forEach((el) => el.classList.toggle("is-active", el.getAttribute(key) === value));
      const showView = () => {
        const view = card.querySelector("[data-gh-pic].is-active")?.dataset.ghPic || "0";
        card.querySelectorAll(".gh-pic-set").forEach((set) => {
          const imgs = set.querySelectorAll("[data-gh-pic-img]");
          show(imgs, "data-gh-pic-img", imgs.length > +view ? view : "0");
        });
      };
      if (tab.dataset.ghTab != null) {
        const group = tab.closest(".gh-group");
        group.querySelectorAll("[data-gh-tab]").forEach((b) => b.classList.toggle("is-active", b === tab));
        show(group.querySelectorAll(":scope > .gh-panel"), "data-gh-panel", tab.dataset.ghTab);
        if (group.dataset.ghGroup === "inputs") {
          const sets = card.querySelectorAll(".gh-pic-set");
          if (sets.length > 1) show(sets, "data-gh-set", tab.dataset.ghTab);
        }
      } else {
        card.querySelectorAll("[data-gh-pic]").forEach((b) => b.classList.toggle("is-active", b === tab));
      }
      showView();
    });

    // In a local preview the website is served from this same origin, so its links go there
    // rather than to the live site.
    if (!/^(localhost|127\.0\.0\.1)$/.test(window.location.hostname)) return;
    document.addEventListener("click", (e) => {
      const a = e.target.closest && e.target.closest('a[href^="https://alpaca4d.github.io/"]');
      if (!a || e.defaultPrevented || e.metaKey || e.ctrlKey) return;
      e.preventDefault();
      window.location.href = window.location.origin + new URL(a.href).pathname;
    }, true);
  },
};
