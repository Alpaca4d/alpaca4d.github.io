// The introductory talk's deck: what a deck needs over the site's own effects (site.js) - a progress
// bar, the slide number, the keys to move between slides, a timer against the plan, the speaker's
// notes; and its own animations - the title's bridge buckling, the checks filling to their limits, the
// numbers counting up, and the run of designs Galapagos meets on its way to the lightest bridge.

(function () {
  const reduceMotion = window.matchMedia("(prefers-reduced-motion: reduce)").matches;
  const slides = [...document.querySelectorAll(".slide")];
  const bar = document.querySelector(".deck-progress i");
  const numberButton = document.getElementById("deck-number");
  const timerButton = document.getElementById("deck-timer");
  const notesButton = document.getElementById("deck-notes-button");
  const notesPanel = document.getElementById("deck-notes");

  slides.forEach((s, i) => {
    s.id = "slide-" + (i + 1);
    const n = document.createElement("span");
    n.className = "slide-num";
    n.textContent = String(i + 1).padStart(2, "0") + " / " + String(slides.length).padStart(2, "0");
    s.appendChild(n);
  });

  // ---- Which slide is on screen: the one across the middle of the screen ----
  let current = 0;
  const whichSlide = () => {
    const middle = window.innerHeight / 2;
    let k = 0;
    slides.forEach((s, i) => { if (s.getBoundingClientRect().top <= middle) k = i; });
    return k;
  };
  const go = (k) => {
    k = Math.max(0, Math.min(slides.length - 1, k));
    slides[k].scrollIntoView({ behavior: reduceMotion ? "auto" : "smooth", block: "start" });
  };

  // ---- Timer: started by a click or T; each slide says when, in minutes, it should come up ----
  let started = null, paused = 0, pausedAt = null;
  const elapsed = () => (started === null ? 0 : ((pausedAt || Date.now()) - started - paused) / 1000);
  const clock = (s) => String(Math.floor(s / 60)).padStart(2, "0") + ":" + String(Math.floor(s % 60)).padStart(2, "0");
  const toggleTimer = () => {
    if (started === null) started = Date.now();
    else if (pausedAt) { paused += Date.now() - pausedAt; pausedAt = null; }
    else pausedAt = Date.now();
    tick();
  };
  const tick = () => {
    const s = elapsed();
    const plan = Number(slides[current].dataset.at || 0);
    timerButton.textContent = (started === null ? "start " : pausedAt ? "paused " : "") + clock(s) + " / 45:00";
    // Ahead or behind the plan by more than a minute, the timer says so in colour and in words.
    const drift = s / 60 - plan;
    timerButton.classList.toggle("late", started !== null && drift > 1.5);
    timerButton.classList.toggle("early", started !== null && drift < -1.5);
    timerButton.title = started === null ? "Click or press T to start the 45-minute timer"
      : `Plan for this slide: ${plan} min. You are ${drift >= 0 ? drift.toFixed(1) + " min behind" : (-drift).toFixed(1) + " min ahead"}.`;
  };
  setInterval(tick, 1000);

  // ---- Notes: N shows the current slide's ----
  const showNotes = () => {
    const notes = slides[current].querySelector(".notes");
    notesPanel.innerHTML = "<h4>Notes - slide " + (current + 1) + "</h4>" + (notes ? notes.innerHTML : "<p>No notes.</p>");
  };
  const toggleNotes = () => { notesPanel.hidden = !notesPanel.hidden; if (!notesPanel.hidden) showNotes(); };

  const onScroll = () => {
    const doc = document.documentElement;
    const t = doc.scrollTop / Math.max(1, doc.scrollHeight - window.innerHeight);
    bar.style.width = (t * 100).toFixed(2) + "%";
    const k = whichSlide();
    if (k !== current) {
      current = k;
      if (!notesPanel.hidden) showNotes();
      tick();
      // The address names the slide, so that a reload in rehearsal comes back to it.
      history.replaceState(null, "", "#slide-" + (k + 1));
    }
    numberButton.textContent = String(current + 1).padStart(2, "0") + " / " + String(slides.length).padStart(2, "0");
  };
  window.addEventListener("scroll", onScroll, { passive: true });
  window.addEventListener("resize", onScroll);

  // ---- Every slide fits one screen: on a screen too short for one, it is scaled down, as a whole, to fit ----
  // Only where the slides are presented, wide enough for two columns: a phone reads them by scrolling.
  const fitOne = (s) => {
    const wrap = s.querySelector(":scope > .wrap");
    if (!wrap) return;
    const cs = getComputedStyle(s);
    const room = window.innerHeight - parseFloat(cs.paddingTop) - parseFloat(cs.paddingBottom);
    const k = window.innerWidth >= 760 ? Math.min(1, room / wrap.offsetHeight) : 1;
    s.classList.toggle("squeezed", k < 1);
    s.style.setProperty("--k", k.toFixed(4));
  };
  const fit = () => slides.forEach(fitOne);
  fit();
  window.addEventListener("resize", fit);
  // A slide grows when its pictures arrive (lazily, as it comes near) or the fonts do: fitted again then.
  if ("ResizeObserver" in window) {
    const ro = new ResizeObserver((entries) => entries.forEach((e) => fitOne(e.target.parentElement)));
    slides.forEach((s) => { const w = s.querySelector(":scope > .wrap"); if (w) ro.observe(w); });
  }

  // Opened at #slide-N: there, at once.
  const asked = /^#slide-(\d+)$/.exec(location.hash);
  if (asked) slides[Math.min(slides.length, Number(asked[1])) - 1]?.scrollIntoView({ block: "start" });
  onScroll();
  tick();

  // A slide taller than the screen is stepped through first, most of a screen at a time; then the next.
  const behavior = reduceMotion ? "auto" : "smooth";
  const next = () => {
    const r = slides[current].getBoundingClientRect();
    if (r.bottom > window.innerHeight + 30) window.scrollBy({ top: Math.min(window.innerHeight * 0.8, r.bottom - window.innerHeight + 8), behavior });
    else go(current + 1);
  };
  const back = () => {
    const r = slides[current].getBoundingClientRect();
    if (r.top < -30) window.scrollBy({ top: -Math.min(window.innerHeight * 0.8, -r.top), behavior });
    else go(current - 1);
  };
  numberButton.addEventListener("click", next);
  timerButton.addEventListener("click", toggleTimer);
  notesButton.addEventListener("click", toggleNotes);
  document.addEventListener("keydown", (e) => {
    if (e.target.closest("input, textarea, select") || e.metaKey || e.ctrlKey || e.altKey) return;
    const k = e.key;
    if (k === "ArrowDown" || k === "ArrowRight" || k === "PageDown" || (k === " " && !e.shiftKey)) { e.preventDefault(); next(); }
    else if (k === "ArrowUp" || k === "ArrowLeft" || k === "PageUp" || (k === " " && e.shiftKey)) { e.preventDefault(); back(); }
    else if (k === "Home") { e.preventDefault(); go(0); }
    else if (k === "End") { e.preventDefault(); go(slides.length - 1); }
    else if (k === "n" || k === "N") toggleNotes();
    else if (k === "t" || k === "T") toggleTimer();
    else if (k === "f" || k === "F") {
      if (document.fullscreenElement) document.exitFullscreen();
      else document.documentElement.requestFullscreen?.();
    }
  });

  // ---- Laser pointer: L held shows a red dot where the mouse is, with a short trail that fades, easy to
  // follow over a video call; a quick tap of L keeps it on until the next tap. The arrow hides meanwhile ----
  (() => {
    const laser = document.createElement("canvas");
    laser.className = "deck-laser";
    laser.setAttribute("aria-hidden", "true");
    document.body.appendChild(laser);
    const ctx = laser.getContext("2d");
    const life = reduceMotion ? 0 : 340; // how long a point of the trail lasts, in ms
    const trail = []; // [x, y, time]
    let x = -100, y = -100, on = false, locked = false, pressed = 0, raf = 0;
    const size = () => {
      const r = laser.getBoundingClientRect();
      const dpr = Math.min(2, window.devicePixelRatio || 1);
      laser.width = Math.round(r.width * dpr);
      laser.height = Math.round(r.height * dpr);
      ctx.setTransform(dpr, 0, 0, dpr, 0, 0);
    };
    size();
    window.addEventListener("resize", size);
    const disc = (r, fill) => { ctx.fillStyle = fill; ctx.beginPath(); ctx.arc(x, y, r, 0, 2 * Math.PI); ctx.fill(); };
    const draw = (now) => {
      ctx.clearRect(0, 0, laser.width, laser.height);
      while (trail.length && now - trail[0][2] > life) trail.shift();
      ctx.lineCap = "round";
      for (let i = 1; i < trail.length; i++) {
        const a = 1 - (now - trail[i][2]) / life;
        ctx.strokeStyle = `rgba(255, 32, 32, ${(0.6 * a).toFixed(3)})`;
        ctx.lineWidth = 2 + 9 * a;
        ctx.beginPath();
        ctx.moveTo(trail[i - 1][0], trail[i - 1][1]);
        ctx.lineTo(trail[i][0], trail[i][1]);
        ctx.stroke();
      }
      if (on) {
        // A glow, then a white ring, so that the red dot reads on the red and orange slides too.
        const glow = ctx.createRadialGradient(x, y, 0, x, y, 28);
        glow.addColorStop(0, "rgba(255, 32, 32, .5)");
        glow.addColorStop(1, "rgba(255, 32, 32, 0)");
        disc(28, glow);
        disc(9.5, "#fff");
        disc(7, "#ff1a1a");
      }
      raf = on || trail.length ? requestAnimationFrame(draw) : 0;
    };
    const wake = () => { if (!raf) raf = requestAnimationFrame(draw); };
    const show = (v) => { on = v; document.documentElement.classList.toggle("laser-on", v); wake(); };
    window.addEventListener("pointermove", (e) => {
      x = e.clientX; y = e.clientY;
      if (on) { trail.push([x, y, performance.now()]); wake(); }
    }, { passive: true });
    const isL = (e) => e.key === "l" || e.key === "L";
    document.addEventListener("keydown", (e) => {
      if (!isL(e) || e.repeat || e.target.closest("input, textarea, select") || e.metaKey || e.ctrlKey || e.altKey) return;
      if (locked) { locked = false; show(false); return; } // a tap while it is kept on turns it off
      pressed = performance.now();
      show(true);
    });
    document.addEventListener("keyup", (e) => {
      if (!isL(e) || !pressed) return;
      const tap = performance.now() - pressed < 250;
      pressed = 0;
      if (tap) locked = true;
      else show(false);
    });
    window.addEventListener("blur", () => { pressed = 0; locked = false; show(false); });
  })();

  // ---- Seen once: a class for what animates in, and the counters with decimals ----
  const once = (els, run, threshold = 0.35) => {
    if (!("IntersectionObserver" in window) || reduceMotion) { els.forEach(run); return; }
    const io = new IntersectionObserver((entries) => {
      entries.forEach((e) => { if (e.isIntersecting) { run(e.target); io.unobserve(e.target); } });
    }, { threshold });
    els.forEach((el) => io.observe(el));
  };

  const countUp = (el) => {
    const end = Number(el.dataset.num);
    const decimals = Number(el.dataset.decimals || 0);
    const from = Number(el.dataset.from || 0);
    const show = (v) => { el.textContent = v.toFixed(decimals); };
    if (reduceMotion) { show(end); return; }
    const t0 = performance.now(), dur = 1300;
    const step = (t) => {
      const k = Math.min(1, (t - t0) / dur);
      show(from + (end - from) * (1 - Math.pow(1 - k, 3)));
      if (k < 1) requestAnimationFrame(step);
    };
    requestAnimationFrame(step);
  };
  once([...document.querySelectorAll("[data-num]")], countUp, 0.6);
  once([...document.querySelectorAll(".agenda, .check")], (el) => el.classList.add("in"));

  // ---- Checks: the value as a bar, the limit as a tick ----
  // A check reads data-value, data-limit, data-max and data-unit; data-below="1" when lower is the
  // better side (utilisation). It writes its own head, bar and foot.
  const fillCheck = (el, value) => {
    const limit = Number(el.dataset.limit), max = Number(el.dataset.max), unit = el.dataset.unit || "";
    const below = el.dataset.below === "1";
    const ok = below ? value <= limit : value >= limit;
    const label = el.dataset.label;
    const spoken = label.replace(/<[^>]+>/g, "");
    const decimals = Number(el.dataset.decimals || 2);
    el.classList.toggle("passes", ok);
    el.classList.toggle("fails", !ok);
    el.innerHTML =
      `<div class="check-head"><b>${label}</b><span class="verdict ${ok ? "pass" : "fail"}">${ok ? "✓ passes" : "✗ fails"}</span></div>` +
      `<div class="check-bar" role="img" aria-label="${spoken}: ${value.toFixed(decimals)}${unit}, limit ${limit}${unit}"><i style="--w:${Math.min(100, (100 * value) / max).toFixed(1)}%"></i><em style="--t:${Math.min(100, (100 * limit) / max).toFixed(1)}%" title="limit ${limit}${unit}"></em></div>` +
      `<div class="check-foot"><span>${value.toFixed(decimals)}${unit}</span><span>${below ? "at most" : "at least"} ${limit}${unit}</span></div>`;
  };
  document.querySelectorAll(".check[data-value]").forEach((el) => fillCheck(el, Number(el.dataset.value)));

  // ---- Played each time a slide comes up: started when half of it is on screen (or it fills half the
  // screen, on a phone where it is taller than one), reset once it has left - a slide that only touches the
  // screen's edge, as the one before does when the next is in place, has left ----
  const whileShown = (el, enter, leave) => {
    if (!("IntersectionObserver" in window) || reduceMotion) { enter(); return; }
    new IntersectionObserver((entries) => entries.forEach((e) => {
      if (e.intersectionRect.height >= 0.5 * Math.min(e.boundingClientRect.height, window.innerHeight)) enter();
      else if (!e.isIntersecting) leave();
    }), { threshold: [...Array(21).keys()].map((i) => i / 20), rootMargin: "-1px 0px" }).observe(el);
  };
  // A clock for an animation of `dur` ms, starting `delay` ms after start(): t from 0 to 1, eased out.
  const clockFor = (dur, delay, draw) => {
    let t0 = null;
    const t = () => (reduceMotion ? 1 : t0 === null ? 0 : Math.max(0, Math.min(1, (performance.now() - t0) / dur)));
    const frame = () => { draw(t()); if (t0 !== null && t() < 1) requestAnimationFrame(frame); };
    return {
      t,
      start: () => { if (t0 !== null) return; t0 = performance.now() + delay; requestAnimationFrame(frame); },
      reset: () => { t0 = null; draw(0); },
    };
  };

  // ---- The definition: its wires draw in one after another, as on the home page, but on a clock rather than
  // with the scroll, since the slide fits the screen and does not scroll ----
  document.querySelectorAll("[data-deck-definition]").forEach((def) => {
    const svg = def.querySelector("svg.wires");
    const comps = [...def.querySelectorAll(".gh[data-id]")];
    const byId = Object.fromEntries(comps.map((c) => [c.dataset.id, c]));
    const links = def.dataset.deckDefinition.split(",").map((s) => s.trim()).filter(Boolean).map((s) => {
      const [[a, ai], [b, bi]] = s.split(">").map((end) => end.split(":"));
      return { a, ai: Number(ai), b, bi: Number(bi) };
    });
    const ns = "http://www.w3.org/2000/svg";
    const paths = links.map(() => {
      const glow = document.createElementNS(ns, "path");
      glow.setAttribute("class", "glow");
      const p = document.createElementNS(ns, "path");
      svg.append(glow, p);
      return { p, glow, len: 0 };
    });
    const grid = def.querySelector(".def-grid");
    const nodes = [...grid.children];

    const draw = (t) => {
      const n = links.length;
      const lit = new Set([links[0]?.a]);
      links.forEach((l, i) => {
        const k = Math.min(1, Math.max(0, t * n - i));
        const off = paths[i].len * (1 - k);
        paths[i].p.style.strokeDashoffset = off;
        paths[i].glow.style.strokeDashoffset = off;
        paths[i].glow.style.opacity = k > 0 && k < 1 ? 0.45 : 0;
        if (k > 0) lit.add(l.a);
        if (k >= 1) lit.add(l.b);
      });
      if (t <= 0) lit.clear();
      comps.forEach((c) => c.classList.toggle("on", lit.has(c.dataset.id)));
    };
    const clock = clockFor(2600, 350, draw);

    // In screen pixels, from the definition's corner, which the wires' viewBox matches: right on a squeezed
    // slide too, where `scale` is how much it is drawn smaller.
    const layout = () => {
      const box = def.getBoundingClientRect();
      const scale = box.width / Math.max(1, def.offsetWidth);
      svg.setAttribute("viewBox", `0 0 ${box.width} ${box.height}`);
      // A port's centre: 16 px outside its label, as the CSS draws the circles.
      const port = (comp, side, i) => {
        const spans = comp.querySelectorAll(`.gh-io.${side} span`);
        const r = spans[Math.min(i, spans.length - 1)].getBoundingClientRect();
        return { x: (side === "out" ? r.right + 16 * scale : r.left - 16 * scale) - box.left, y: r.top + r.height / 2 - box.top };
      };
      const cols = getComputedStyle(grid).gridTemplateColumns.split(" ").length;
      const rows = nodes.map((nd, i) => {
        const r = nd.getBoundingClientRect();
        return { row: Math.floor(i / cols), top: r.top - box.top, bottom: r.bottom - box.top };
      });
      links.forEach((l, i) => {
        const A = port(byId[l.a], "out", l.ai);
        const B = port(byId[l.b], "in", l.bi);
        const ra = rows[nodes.indexOf(byId[l.a].closest(".node"))].row;
        const rb = rows[nodes.indexOf(byId[l.b].closest(".node"))].row;
        let d;
        if (B.x < A.x + 40 && rb > ra) {
          // Back to the start of the next row: out past the component, along the gap between the rows, and
          // into the input, as a tidy canvas would; the loops may reach into the margin, not off the screen.
          const gapY = (Math.max(...rows.filter((r) => r.row === ra).map((r) => r.bottom)) +
                        Math.min(...rows.filter((r) => r.row === rb).map((r) => r.top))) / 2;
          const roomRight = document.documentElement.clientWidth - box.left - A.x - 8;
          const roomLeft = box.left + B.x - 8;
          const k = Math.max(16, Math.min(110 * scale, roomRight, roomLeft)) / 0.75;
          d = `M${A.x},${A.y} C${A.x + k},${A.y} ${A.x + k},${gapY} ${A.x},${gapY} L${B.x},${gapY} C${B.x - k},${gapY} ${B.x - k},${B.y} ${B.x},${B.y}`;
        } else {
          const dx = Math.max(60 * scale, Math.abs(B.x - A.x) * 0.5);
          d = `M${A.x},${A.y} C${A.x + dx},${A.y} ${B.x - dx},${B.y} ${B.x},${B.y}`;
        }
        [paths[i].p, paths[i].glow].forEach((el) => el.setAttribute("d", d));
        // The site's 3 px wire and 9 px glow, drawn smaller with the slide.
        paths[i].p.style.strokeWidth = 3 * scale;
        paths[i].glow.style.strokeWidth = 9 * scale;
        paths[i].len = paths[i].p.getTotalLength();
        [paths[i].p, paths[i].glow].forEach((el) => { el.style.strokeDasharray = `${paths[i].len}`; });
      });
      draw(clock.t());
    };
    if ("ResizeObserver" in window) new ResizeObserver(layout).observe(def);
    window.addEventListener("resize", layout);
    window.addEventListener("load", layout);
    if (document.fonts) document.fonts.ready.then(layout);
    layout();
    whileShown(def, clock.start, clock.reset);
  });

  // ---- The timeline: the rail fills and each year lights up as the fill reaches it, on a clock ----
  document.querySelectorAll("[data-deck-timeline]").forEach((tl) => {
    const rail = tl.querySelector(".rail");
    const fill = rail.querySelector("i");
    const moments = [...tl.querySelectorAll(".moment")];
    const clock = clockFor(2400, 250, (t) => {
      fill.style.height = (t * 100).toFixed(2) + "%";
      // Each year's dot is 16 px below the top of its entry; offsets are the timeline's own, unscaled.
      const reach = rail.offsetTop + t * rail.offsetHeight;
      moments.forEach((m) => m.classList.toggle("on", t > 0 && m.offsetTop + 16 <= reach + 1));
    });
    clock.reset();
    whileShown(tl, clock.start, clock.reset);
  });

  // ---- Headings: each word in a span of its own, which rises into view when the slide comes up ----
  // Text that touches the word before it (the full stop in .dot) stays with that word, so it never wraps alone.
  document.querySelectorAll(".slide .h2, .slide .display").forEach((h) => {
    let last = null;
    [...h.childNodes].forEach((node) => {
      if (node.nodeType === Node.TEXT_NODE) {
        const frag = document.createDocumentFragment();
        node.textContent.split(/(\s+)/).forEach((part) => {
          if (!part) return;
          if (/^\s+$/.test(part)) { frag.append(part); last = null; return; }
          const w = document.createElement("span"), inner = document.createElement("span");
          w.className = "w";
          inner.textContent = part;
          w.append(inner);
          frag.append(w);
          last = inner;
        });
        node.replaceWith(frag);
      } else if (node.nodeType === Node.ELEMENT_NODE) {
        if (last) { last.append(node); return; }
        const w = document.createElement("span"), inner = document.createElement("span");
        w.className = "w";
        node.replaceWith(w);
        inner.append(node);
        w.append(inner);
        last = inner;
      }
    });
    h.querySelectorAll(".w > span").forEach((s, i) => s.style.setProperty("--i", i));
    whileShown(h, () => h.classList.add("words-in"), () => h.classList.remove("words-in"));
  });

  // ---- The demos' slides: their definition to download, top right ----
  const downloadIcon = '<svg viewBox="0 0 24 24" aria-hidden="true"><path d="M12 3v12m0 0-5-5m5 5 5-5M4 20h16" fill="none" stroke="currentColor" stroke-width="2.6" stroke-linecap="round" stroke-linejoin="round"/></svg>';
  slides.forEach((s) => {
    if (!s.dataset.gh) return;
    const a = document.createElement("a");
    a.className = "deck-gh";
    a.href = s.dataset.gh;
    a.setAttribute("download", "");
    a.title = "Download " + s.dataset.ghName;
    a.innerHTML = downloadIcon + s.dataset.ghName;
    s.appendChild(a);
  });

  // ---- The projects: a carousel turning by itself while on screen; a click on a side card or a bar jumps ----
  document.querySelectorAll("[data-carousel]").forEach((car) => {
    const cards = [...car.querySelectorAll(".car-card")];
    const dots = car.querySelector(".car-dots");
    const n = cards.length, every = 4500;
    car.style.setProperty("--every", every + "ms");
    let at = 0, timer = null;
    const bars = cards.map((c, i) => {
      const b = document.createElement("button");
      b.type = "button";
      b.setAttribute("aria-label", `Project ${i + 1}: ${c.querySelector("b").textContent}`);
      b.append(document.createElement("i"));
      b.addEventListener("click", () => { show(i); restart(); });
      dots.append(b);
      return b;
    });
    const show = (i) => {
      at = (i + n) % n;
      cards.forEach((c, k) => {
        // How far from the front, the short way round: the front card 0, its neighbours -1 and 1.
        let d = k - at;
        if (d > n / 2) d -= n;
        if (d < -n / 2) d += n;
        const ad = Math.abs(d);
        c.style.setProperty("--d", d);
        c.style.setProperty("--ad", ad);
        c.style.setProperty("--o", ad === 0 ? 1 : ad === 1 ? 0.85 : 0);
        c.style.setProperty("--b", ad === 0 ? 1 : 0.45);
        c.style.setProperty("--z", 10 - ad);
        c.classList.toggle("on", d === 0);
        c.setAttribute("aria-hidden", d === 0 ? "false" : "true");
      });
      bars.forEach((b, k) => b.classList.toggle("on", k === at));
      // The front bar fills again from empty.
      const fill = bars[at].querySelector("i");
      fill.style.animation = "none";
      void fill.offsetWidth;
      fill.style.animation = "";
    };
    const play = () => {
      car.classList.remove("car-paused");
      if (!timer && !reduceMotion) timer = setInterval(() => show(at + 1), every);
    };
    const stop = () => { clearInterval(timer); timer = null; car.classList.add("car-paused"); };
    const restart = () => { stop(); play(); };
    cards.forEach((c, k) => c.addEventListener("click", () => { if (k !== at) { show(k); restart(); } }));
    car.querySelectorAll(".car-arrow").forEach((b) => b.addEventListener("click", () => { show(at + Number(b.dataset.dir)); restart(); }));
    show(0);
    stop();
    whileShown(car, () => { show(at); play(); }, stop);
  });

  // ---- The teaser: played from the start each time its slide comes up, paused when it leaves, a click
  // pauses or plays it; fetched in full only once the deck is within two screens of it ----
  document.querySelectorAll("[data-teaser]").forEach((video) => {
    const fig = video.closest(".teaser");
    const bar = fig.querySelector(".teaser-bar");
    const paused = () => fig.classList.toggle("paused", video.paused && !video.ended);
    ["play", "pause", "ended"].forEach((e) => video.addEventListener(e, paused));
    video.addEventListener("timeupdate", () =>
      bar.style.setProperty("--p", ((100 * video.currentTime) / (video.duration || 1)).toFixed(2) + "%"));
    fig.addEventListener("click", () => (video.paused ? video.play() : video.pause()));
    if ("IntersectionObserver" in window) {
      const near = new IntersectionObserver((entries) => {
        if (entries.some((e) => e.isIntersecting)) { video.preload = "auto"; near.disconnect(); }
      }, { rootMargin: "200% 0px" });
      near.observe(fig);
    }
    if (reduceMotion) { paused(); return; } // no autoplay: the play button waits for a click
    let shown = false;
    whileShown(fig.closest(".slide"), () => {
      if (shown) return;
      shown = true;
      video.currentTime = 0;
      video.play().catch(paused);
    }, () => { shown = false; video.pause(); });
  });

  // ---- Why: the usual way and Alpaca4d's, on one time axis ----
  // The usual way models, exports, rebuilds the model in the analysis program from scratch, analyses and
  // reports: one option, and the next only starting. With Alpaca4d the model is built once, then every option
  // is analysed in a second or so - a hundred and more in the same time - and the best three so far go to the
  // client. The options are made up, to show the flow: bridges lighter or heavier, passing or not.
  const race = document.querySelector(".race-canvas");
  if (race) {
    const ctx = race.getContext("2d");
    const css = getComputedStyle(document.documentElement);
    const C = (name, fallback) => css.getPropertyValue(name).trim() || fallback;
    const ink = C("--ink", "#2a2d31"), ink2 = C("--ink-2", "#4a4f57"), ink3 = C("--ink-3", "#6f747c");
    const red = C("--red", "#e8312f"), orange = C("--orange", "#ff7a2f"), green = C("--green", "#a6c80a");
    const blue = C("--blue", "#4287f5"), purple = C("--purple", "#9b3fe0");
    const okInk = "#3c6e00", noInk = "#c40000";
    // The usual way's steps, as shares of the time axis: option A, then B begun.
    const usual = [["Model", 0.13, blue], ["Export", 0.07, purple], ["Rebuild from scratch", 0.3, red],
                   ["Analyse", 0.13, orange], ["Report", 0.12, green], ["Model", 0.13, blue], ["Export", 0.12, purple]];
    const optionA = 0.75;           // where the usual way finishes its first option
    const once = 0.13;              // Alpaca4d: the model, built once
    const every = 0.0075;           // then an option every so often
    let seed = 7;
    const rnd = () => { seed = (seed * 16807) % 2147483647; return (seed - 1) / 2147483646; };
    const options = [];
    for (let i = 0; once + i * every <= 1 + 1e-9; i++) {
      const end = 1.4 + rnd() * 1.8, mid = 1.4 + rnd() * 1.8, panels = 6 + Math.floor(rnd() * 9);
      const steel = 3.6 + 0.9 * Math.abs(mid - 1.5) + 0.5 * Math.abs(end - 2) + 0.06 * Math.abs(panels - 10) + rnd() * 1.6;
      const passes = mid < 2.3 ? rnd() > 0.25 : rnd() > 0.7;
      options.push({ n: i + 1, end, mid, panels, steel, passes });
    }
    let w = 0, h = 0;
    const size = () => {
      const r = race.getBoundingClientRect();
      const dpr = Math.min(2, window.devicePixelRatio || 1);
      race.width = Math.round(r.width * dpr);
      race.height = Math.round(r.height * dpr);
      ctx.setTransform(dpr, 0, 0, dpr, 0, 0);
      w = r.width; h = r.height;
    };
    const font = (weight, px, mono) => `${weight} ${px}px ${mono ? "'Overpass Mono', ui-monospace, monospace" : "Overpass, ui-sans-serif, sans-serif"}`;
    const box = (x, y, bw, bh, r) => { ctx.beginPath(); if (ctx.roundRect) ctx.roundRect(x, y, bw, bh, r); else ctx.rect(x, y, bw, bh); };
    // A small Pratt truss, its depth from the ends to midspan as the option says.
    const truss = (x, y, cw, ch, o, colour) => {
      // A 30 m span across the card, depths drawn 2.5 times deeper than they are, the truss in the card's middle.
      const n = o.panels, sc = Math.min((ch - 6) / 3.3, ((cw - 8) / 30) * 2.5), by = y + ch / 2 + (3.3 * sc) / 2;
      const X = (i) => x + 4 + ((cw - 8) * i) / n;
      const D = (i) => { const t = i / n; return o.end + (o.mid - o.end) * 4 * t * (1 - t); };
      ctx.strokeStyle = colour; ctx.lineCap = "round"; ctx.lineJoin = "round";
      ctx.lineWidth = 1.4; ctx.beginPath();
      for (let i = 0; i <= n; i++) { ctx.moveTo(X(i), by); ctx.lineTo(X(i), by - D(i) * sc); }
      for (let i = 0; i < n; i++) {
        const hi = i + 1 <= n / 2 ? i : i + 1, lo = i + 1 <= n / 2 ? i + 1 : i;
        ctx.moveTo(X(hi), by - D(hi) * sc); ctx.lineTo(X(lo), by);
      }
      ctx.stroke();
      ctx.lineWidth = 2.4; ctx.beginPath(); ctx.moveTo(X(0), by); ctx.lineTo(X(n), by);
      for (let i = 0; i <= n; i++) (i ? ctx.lineTo : ctx.moveTo).call(ctx, X(i), by - D(i) * sc);
      ctx.stroke();
    };
    const shown = new Map();        // the option in each of the best three's cards, and when it arrived
    const draw = (p, done, now) => {
      ctx.clearRect(0, 0, w, h);
      // Three sizes: a phone's, a middling screen's, and a screen the talk is presented from, its text 16 px and over.
      const narrow = w < 640, big = w >= 1000;
      const fs = (n, m, b) => (narrow ? n : big ? b : m);
      const x0 = narrow ? 96 : big ? 236 : 176, x1 = w - (narrow ? 74 : 132), lw = x1 - x0;
      const X = (t) => x0 + lw * t;
      const laneH = Math.max(30, Math.min(46, h * 0.12));
      const y1 = 28, y2 = y1 + laneH + 30, axis = y2 + laneH + (big ? 30 : 18), cardsTop = axis + 22;
      const count = Math.max(0, Math.floor((p - once) / every + 1e-9) + (p >= once ? 1 : 0));
      // Labels on the left.
      const label = (y, title, sub, colour) => {
        ctx.fillStyle = colour || ink; ctx.font = font(800, fs(13, 16, 20)); ctx.textBaseline = "alphabetic";
        ctx.fillText(title, 6, y + laneH / 2 - 1);
        ctx.fillStyle = ink3; ctx.font = font(600, fs(10, 12, 16), true);
        ctx.fillText(sub, 6, y + laneH / 2 + (big ? 19 : 15));
      };
      label(y1, "The usual way", "export, rebuild, repeat");
      label(y2, "With Alpaca4d", "one model, all options");
      // The lanes: what is left of the time, light grey.
      [y1, y2].forEach((y) => { box(x0, y, lw, laneH, 8); ctx.fillStyle = "#eef0f3"; ctx.fill(); });
      // The usual way, step by step, as far as the time has got.
      let s = 0;
      ctx.textBaseline = "middle";
      usual.forEach(([name, share, colour]) => {
        const a = s, b = s + share;
        s = b;
        if (p <= a) return;
        const xa = X(a), xb = X(Math.min(b, p));
        box(xa + 1, y1, Math.max(0, xb - xa - 2), laneH, 6); ctx.fillStyle = colour; ctx.fill();
        if (name.startsWith("Rebuild")) {
          // The waste: hatched.
          ctx.save(); ctx.clip();
          ctx.strokeStyle = "rgba(255,255,255,0.35)"; ctx.lineWidth = 6;
          for (let x = xa - laneH; x < xb + laneH; x += 16) { ctx.beginPath(); ctx.moveTo(x, y1 + laneH); ctx.lineTo(x + laneH, y1); ctx.stroke(); }
          ctx.restore();
        }
        ctx.lineWidth = 2; ctx.strokeStyle = ink; box(xa + 1, y1, Math.max(0, xb - xa - 2), laneH, 6); ctx.stroke();
        // The step's name, as large as its box takes; smaller in a short box, and none in a box too short even so.
        const fits = (narrow ? [10] : big ? [16, 13] : [13]).some((px) => { ctx.font = font(800, px); return xb - xa - 12 > ctx.measureText(name).width; });
        if (fits) { ctx.fillStyle = colour === red || colour === purple || colour === blue ? "#fff" : ink; ctx.fillText(name, xa + 8, y1 + laneH / 2 + 1); }
      });
      // Its options, over the lane.
      ctx.font = font(700, fs(10, 12, 16), true); ctx.fillStyle = ink2; ctx.textBaseline = "alphabetic";
      if (p > 0) ctx.fillText("Option A", X(0) + 2, y1 - 8);
      if (p > optionA) ctx.fillText("Option B ...", X(optionA) + 4, y1 - 8);
      // Alpaca4d: the model once, then an option every tick, each green if it passes, orange if not.
      if (p > 0) {
        const xb = X(Math.min(once, p));
        box(X(0) + 1, y2, Math.max(0, xb - X(0) - 2), laneH, 6); ctx.fillStyle = blue; ctx.fill();
        ctx.lineWidth = 2; ctx.strokeStyle = ink; ctx.stroke();
        ctx.font = font(800, fs(10, 13, 16)); ctx.textBaseline = "middle";
        if (xb - X(0) - 12 > ctx.measureText("Model once").width) { ctx.fillStyle = "#fff"; ctx.fillText("Model once", X(0) + 8, y2 + laneH / 2 + 1); }
      }
      const tick = Math.max(2, lw * every * 0.62);
      for (let k = 0; k < count && k < options.length; k++) {
        const x = X(once + k * every);
        ctx.fillStyle = options[k].passes ? green : orange;
        ctx.fillRect(x + 1, y2 + 6, tick, laneH - 12);
      }
      // When the usual way has its first option: how many Alpaca4d has by then.
      if (p >= optionA) {
        const x = X(optionA);
        ctx.setLineDash([5, 5]); ctx.strokeStyle = ink; ctx.lineWidth = 2;
        ctx.beginPath(); ctx.moveTo(x, y1 - 2); ctx.lineTo(x, y2 + laneH + 6); ctx.stroke(); ctx.setLineDash([]);
        const by = Math.floor((optionA - once) / every) + 1;
        const text = `${by} options by now`;
        ctx.font = font(800, fs(11, 14, 18)); ctx.textBaseline = "middle";
        const tw = ctx.measureText(text).width, bx = Math.min(x - tw / 2 - 10, x1 - tw - 20), byy = y1 + laneH + 15;
        const bh = big ? 30 : 24;
        box(bx, byy - bh / 2, tw + 20, bh, bh / 2); ctx.fillStyle = ink; ctx.fill();
        ctx.fillStyle = "#fff"; ctx.fillText(text, bx + 10, byy + 1);
      }
      // The counts, on the right.
      const counter = (y, n, colour) => {
        ctx.textBaseline = "alphabetic"; ctx.fillStyle = colour;
        ctx.font = font(900, narrow ? 22 : 32); ctx.fillText(String(n), x1 + 14, y + laneH / 2 + 6);
        ctx.fillStyle = ink3; ctx.font = font(600, fs(10, 12, 16), true);
        ctx.fillText(n === 1 ? "option" : "options", x1 + 14, y + laneH / 2 + (big ? 26 : 22));
      };
      counter(y1, p >= optionA ? 1 : 0, ink);
      counter(y2, count, okInk);
      // The time axis.
      ctx.strokeStyle = ink3; ctx.lineWidth = 2; ctx.beginPath(); ctx.moveTo(x0, axis); ctx.lineTo(x1, axis); ctx.stroke();
      ctx.beginPath(); ctx.moveTo(x1, axis); ctx.lineTo(x1 - 9, axis - 5); ctx.moveTo(x1, axis); ctx.lineTo(x1 - 9, axis + 5); ctx.stroke();
      ctx.fillStyle = ink3; ctx.font = font(600, fs(10, 12, 16), true); ctx.textBaseline = "middle"; ctx.fillText("time", x1 + 14, axis);
      // The best three so far, lightest first: to the client once the time is up.
      const passing = options.slice(0, count).filter((o) => o.passes).sort((a, b) => a.steel - b.steel).slice(0, 3);
      label(cardsTop + 4, done ? "To the client" : "Best three", done ? "options A, B, C" : "so far", done ? okInk : ink);
      const gap = 14, cw = (lw - 2 * gap) / 3, ch = Math.max(56, h - cardsTop - 8);
      for (let i = 0; i < 3; i++) {
        const cx = x0 + i * (cw + gap), o = passing[i];
        box(cx, cardsTop, cw, ch, 10);
        ctx.fillStyle = "#fff"; ctx.fill();
        if (!o) { ctx.setLineDash([4, 5]); ctx.strokeStyle = "#c3c7cd"; ctx.lineWidth = 2; ctx.stroke(); ctx.setLineDash([]); continue; }
        if (shown.get(i) !== o.n) shown.set(i, o.n), shown.set("t" + i, now);
        const fresh = Math.max(0, 1 - (now - (shown.get("t" + i) || 0)) / 500);
        ctx.lineWidth = 2 + 2 * fresh; ctx.strokeStyle = fresh > 0 ? green : ink; ctx.stroke();
        truss(cx + 10, cardsTop + 8, cw - 20, ch - 34, o, ink);
        ctx.fillStyle = ink2; ctx.font = font(700, fs(10, 13, 16), true); ctx.textBaseline = "alphabetic";
        ctx.fillText(`#${o.n} · ${o.steel.toFixed(1)} t`, cx + 12, cardsTop + ch - 9);
        ctx.fillStyle = okInk; ctx.textAlign = "right"; ctx.fillText("✓ passes", cx + cw - 12, cardsTop + ch - 9); ctx.textAlign = "left";
        if (done) {
          box(cx - 8, cardsTop - 10, 26, 24, 8); ctx.fillStyle = green; ctx.fill(); ctx.lineWidth = 2; ctx.strokeStyle = ink; ctx.stroke();
          ctx.fillStyle = ink; ctx.font = font(900, 14); ctx.textBaseline = "middle"; ctx.textAlign = "center";
          ctx.fillText("ABC"[i], cx + 5, cardsTop + 2); ctx.textAlign = "left";
        }
      }
    };
    const sweep = 9000, hold = 3500;
    let t0 = null;
    const frame = (now) => {
      if (t0 === null) return;
      const e = (now - t0) % (sweep + hold);
      draw(Math.min(1, e / sweep), e >= sweep, now);
      requestAnimationFrame(frame);
    };
    size();
    draw(1, true, 0);
    if ("ResizeObserver" in window) new ResizeObserver(() => { size(); if (t0 === null) draw(1, true, 0); }).observe(race);
    whileShown(race, () => {
      if (reduceMotion || t0 !== null) return;
      shown.clear(); t0 = performance.now(); requestAnimationFrame(frame);
    }, () => { t0 = null; });
  }

  // ---- The run of designs: each sized for strength, its checks, played one after another ----
  const player = document.querySelector("[data-player]");
  if (player) {
    const designs = JSON.parse(document.getElementById("designs").textContent);
    const stage = player.querySelector(".player-stage");
    const dots = player.querySelector(".player-dots");
    const tag = player.querySelector(".player-tag");
    const steel = player.querySelector("[data-steel]");
    const status = player.querySelector(".player-status");
    const checks = [...player.querySelectorAll(".check")];
    const passes = (d) => d.utilisation <= 1 && d.alpha >= 3 && d.f1 >= 2.5;
    const images = designs.map((d, i) => {
      const img = document.createElement("img");
      img.src = `img/bridge-design-${String(d.img).padStart(2, "0")}.png`;
      img.alt = `Design ${i + 1}: ${d.panels} panels, ${d.end} m deep at the ends and ${d.mid} m at midspan, ${d.steel.toFixed(1)} t of steel`;
      img.loading = "lazy";
      stage.appendChild(img);
      const b = document.createElement("button");
      b.type = "button";
      b.textContent = d.best ? `${i + 1} ★` : i + 1;
      b.title = `Design ${i + 1}: ${d.steel.toFixed(2)} t, ${passes(d) ? "passes" : "fails"}`;
      if (passes(d)) b.classList.add("ok");
      b.addEventListener("click", () => { stop(); show(i); });
      dots.appendChild(b);
      return img;
    });
    let shown = -1, timer = null;
    const show = (i) => {
      shown = i;
      const d = designs[i];
      images.forEach((img, k) => img.classList.toggle("on", k === i));
      [...dots.children].forEach((b, k) => b.classList.toggle("on", k === i));
      const shape = `${d.panels} panels · ${d.end.toFixed(1)} / ${d.mid.toFixed(1)} m deep`;
      tag.textContent = d.best ? `★ Galapagos' pick · ${shape}` : `Design ${i + 1} of ${designs.length} · ${shape}`;
      steel.textContent = d.steel.toFixed(2);
      const values = { alpha: d.alpha, f1: d.f1, utilisation: d.utilisation };
      checks.forEach((c) => { fillCheck(c, values[c.dataset.key]); c.classList.add("in"); });
      const ok = passes(d);
      // The pick is the demo's ending: what it costs against the first design, and what that buys.
      const first = designs[0], more = Math.round((d.steel / first.steel - 1) * 100);
      player.classList.toggle("best", !!d.best);
      status.textContent = d.best
        ? `★ The lightest that passes: ${more}% more steel than design 1 takes α ${first.alpha.toFixed(2)} to ${d.alpha.toFixed(2)}`
        : ok ? "✓ passes every check" : "✗ misses a check: Galapagos weighs it heavier";
      status.style.color = d.best ? "" : ok ? "#3c6e00" : "#c40000";
    };
    // Played once through, it stops on the pick; Play starts it again from the first design.
    const play = () => {
      if (timer || reduceMotion) return;
      timer = setInterval(() => { show((shown + 1) % designs.length); if (designs[shown].best) stop(); }, 2200);
    };
    const stop = () => { clearInterval(timer); timer = null; };
    player.querySelector("[data-play]").addEventListener("click", () => { if (timer) stop(); else play(); });
    show(0);
    if ("IntersectionObserver" in window) {
      new IntersectionObserver((entries) => entries.forEach((e) => (e.isIntersecting ? play() : stop())), { threshold: 0.5 }).observe(player);
    }
  }

  // ---- QR code to this page, when the library loaded ----
  const qr = document.getElementById("qr");
  if (qr && window.QRCode) {
    new window.QRCode(qr, { text: qr.dataset.url, width: 264, height: 264, colorDark: "#2a2d31", colorLight: "#ffffff" });
  }

  // ---- The title's bridge: a pony truss whose top chords buckle sideways, over and over ----
  const canvas = document.querySelector(".bridge-canvas");
  if (canvas) {
    const ctx = canvas.getContext("2d");
    const L = 30, W = 3, n = 10, endDepth = 1.6, midDepth = 2.4;
    const xs = [...Array(n + 1).keys()].map((i) => (L * i) / n);
    const depth = (x) => endDepth + (midDepth - endDepth) * (4 * x * (L - x)) / (L * L);
    // Jet, dark blue for still to dark red for the most moved, as the plugin draws a buckling mode.
    const jet = ["#000080", "#0000ff", "#0080ff", "#00ffff", "#80ff80", "#ffff00", "#ff8000", "#ff0000", "#800000"];
    const colourOf = (u) => jet[Math.max(0, Math.min(jet.length - 1, Math.round(u * (jet.length - 1))))];
    let w = 0, h = 0, scale = 1, ox = 0, oy = 0;
    const size = () => {
      const r = canvas.getBoundingClientRect();
      const dpr = Math.min(2, window.devicePixelRatio || 1);
      canvas.width = Math.round(r.width * dpr);
      canvas.height = Math.round(r.height * dpr);
      ctx.setTransform(dpr, 0, 0, dpr, 0, 0);
      w = r.width; h = r.height;
      scale = Math.min(w / (L + W * 1.6), h / 5.2);
      ox = (w - (L + W * 0.9) * scale) / 2;
      oy = h * 0.78;
    };
    // An oblique view: along x to the right, across y up and to the right, z up.
    const P = (x, y, z) => [ox + (x + y * 0.55) * scale, oy - (z + y * 0.42) * scale];
    const line = (a, b, colour, width) => {
      ctx.strokeStyle = colour; ctx.lineWidth = width;
      ctx.beginPath(); ctx.moveTo(...P(...a)); ctx.lineTo(...P(...b)); ctx.stroke();
    };
    const t0 = performance.now();
    const frame = (now) => {
      const t = (now - t0) / 1000;
      // Drawn in over the first two seconds, then swinging: the top chords out of the trusses' plane in two
      // half-waves, the posts bending with them, coloured by how far each point moves.
      const grow = reduceMotion ? 1 : Math.min(1, t / 2);
      const swing = reduceMotion ? 0.7 : Math.max(0, t - 2) > 0 ? Math.sin((t - 2) * 1.7) * Math.min(1, (t - 2) / 1.2) : 0;
      const amp = 0.9;
      const shift = (x) => amp * swing * Math.sin((2 * Math.PI * x) / L);
      ctx.clearRect(0, 0, w, h);
      ctx.lineCap = "round";
      const grey = getComputedStyle(document.body).color;
      const shown = (x) => x <= L * grow + 1e-9;
      for (const side of [-1, 1]) {
        const y0 = (side * W) / 2;
        for (let i = 0; i < n; i++) {
          const a = xs[i], b = xs[i + 1];
          if (!shown(b)) continue;
          line([a, y0, 0], [b, y0, 0], grey, 2);
          const ua = Math.abs(shift(a)) / amp, ub = Math.abs(shift(b)) / amp;
          line([a, y0 + shift(a), depth(a)], [b, y0 + shift(b), depth(b)], colourOf((ua + ub) / 2), 3.2);
          // Pratt: diagonals down towards the middle.
          const top = b <= L / 2 ? a : b, bottom = b <= L / 2 ? b : a;
          line([top, y0 + shift(top), depth(top)], [bottom, y0, 0], colourOf(Math.abs(shift(top)) / amp / 2), 1.6);
        }
        xs.forEach((x) => {
          if (!shown(x)) return;
          line([x, y0, 0], [x, y0 + shift(x), depth(x)], colourOf(Math.abs(shift(x)) / amp / 2), 2);
        });
      }
      xs.forEach((x, i) => {
        if (!shown(x)) return;
        line([x, -W / 2, 0], [x, W / 2, 0], grey, 1.6);
        if (i < n && shown(xs[i + 1])) {
          const a = i % 2 ? 1 : -1;
          line([x, (a * W) / 2, 0], [xs[i + 1], (-a * W) / 2, 0], grey, 1);
        }
      });
      if (!reduceMotion) requestAnimationFrame(frame);
    };
    size();
    if ("ResizeObserver" in window) new ResizeObserver(() => { size(); if (reduceMotion) frame(performance.now()); }).observe(canvas);
    requestAnimationFrame(frame);
  }
})();
