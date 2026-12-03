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

    const before = router.onAfterRouteChanged;
    router.onAfterRouteChanged = (to) => { before?.(to); startTry(); openType(); };
    startTry();
    openType();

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
