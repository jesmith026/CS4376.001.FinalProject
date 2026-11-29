const pptxgen = require("pptxgenjs");
const path = require("path");
const React = require("react");
const ReactDOMServer = require("react-dom/server");
const sharp = require("sharp");
const fa = require("react-icons/fa");
const { applyTheme } = require("/home/jesmith026/.claude/skills/synced/4b7391ee-6fde-4500-936b-e737e23eff09_7c60a4a9-ac59-4078-bcf4-4c302746e957/pptx/scripts/apply_theme.js");

const REPO = "/run/media/jesmith026/Data/Dev/Repos/ndless/repos/CS4376.001.FinalProject";
const D = (f) => path.join(REPO, "docs/diagrams", f);
const SCR = __dirname;
const OUT = path.join(REPO, "docs/presentation/LibrarySystem-FinalPresentation.pptx");

// Palette: library-at-night ink with a reading-lamp amber accent
const HEX = {
  ink: "154734", ink2: "2D6A52", amber: "E87500", teal: "3E8E6A",
  paper: "FFFFFF", mist: "EEF3EF", text: "1E2B24", muted: "5E6B64",
};
const THEME = {
  name: "UT Dallas",
  headFontFace: "Cambria",
  bodyFontFace: "Calibri",
  colors: {
    dk1: HEX.text, lt1: HEX.paper, dk2: HEX.ink, lt2: HEX.mist,
    accent1: HEX.amber, accent2: HEX.teal, accent3: HEX.ink2,
    accent4: "C75B12", accent5: "8A9A5B", accent6: HEX.muted,
    hlink: HEX.teal, folHlink: HEX.ink2,
  },
};

const pres = new pptxgen();
pres.layout = "LAYOUT_WIDE"; // 13.333 x 7.5
pres.title = "Library Management System — Final Project";
pres.subject = "CS4376.001 Object-Oriented Analysis and Design";
pres.theme = { headFontFace: THEME.headFontFace, bodyFontFace: THEME.bodyFontFace };
const C = pres.SchemeColor;
const W = 13.333, H = 7.5, M = 0.6;

async function icon(Comp, color = "#FFFFFF") {
  const svg = ReactDOMServer.renderToStaticMarkup(React.createElement(Comp, { color, size: 256 }));
  const buf = await sharp(Buffer.from(svg)).resize(256, 256).png().toBuffer();
  return "image/png;base64," + buf.toString("base64");
}

// ---------- Layouts ----------
const FOOT = "CS4376.001  ·  The University of Texas at Dallas";
pres.defineSlideMaster({
  title: "TITLE",
  background: { color: C.background1 },
  objects: [
    { rect: { x: 0, y: 0, w: W, h: H, fill: { color: C.text2 } } },
    { placeholder: { options: { name: "title", type: "title", x: M, y: 2.2, w: 8.8, h: 1.9, fontFace: THEME.headFontFace, fontSize: 48, bold: true, color: C.background1, align: "left", valign: "bottom", margin: 0 }, text: "" } },
    { placeholder: { options: { name: "body", type: "body", x: M, y: 4.3, w: 8.8, h: 1.2, fontSize: 20, color: C.accent1, valign: "top", margin: 0 }, text: "" } },
  ],
});
pres.defineSlideMaster({
  title: "SECTION",
  background: { color: C.text2 },
  objects: [
    { rect: { x: 0, y: 0, w: W, h: H, fill: { color: C.text2 } } },
    { placeholder: { options: { name: "title", type: "title", x: 2.6, y: 2.6, w: 9.5, h: 1.2, fontFace: THEME.headFontFace, fontSize: 40, bold: true, color: C.background1, align: "left", valign: "middle", margin: 0 }, text: "" } },
    { placeholder: { options: { name: "body", type: "body", x: 2.6, y: 3.8, w: 9.5, h: 1.0, fontSize: 18, color: C.background2, valign: "top", margin: 0 }, text: "" } },
  ],
  slideNumber: { x: W - 1.1, y: H - 0.5, w: 0.6, h: 0.3, fontSize: 10, color: C.background2, align: "right" },
});
pres.defineSlideMaster({
  title: "CONTENT",
  background: { color: C.background1 },
  margin: [0.5, 0.6, 0.6, 0.6],
  objects: [
    { placeholder: { options: { name: "title", type: "title", x: M, y: 0.35, w: W - 2 * M, h: 0.85, fontFace: THEME.headFontFace, fontSize: 34, bold: true, color: C.text2, align: "left", valign: "middle", margin: 0 }, text: "" } },
    { text: { text: FOOT, options: { x: M, y: H - 0.5, w: 6, h: 0.3, fontSize: 10, color: C.accent6, margin: 0 } } },
  ],
  slideNumber: { x: W - 1.2, y: H - 0.5, w: 0.6, h: 0.3, fontSize: 10, color: C.accent6, align: "right" },
});

// ---------- helpers ----------
const T = (s, text, o) => s.addText(text, Object.assign({ isTextBox: true, fontSize: 16, color: C.text1, valign: "top", margin: 0 }, o));
const fit = (iw, ih, mw, mh) => { const r = Math.min(mw / iw, mh / ih); return { w: iw * r, h: ih * r }; };
function framedImage(s, file, iw, ih, x, y, mw, mh, name) {
  s.addShape(pres.shapes.RECTANGLE, { x, y, w: mw, h: mh, fill: { color: C.background2 }, line: { color: C.background2 }, objectName: name + " frame" });
  const pad = 0.12; const f = fit(iw, ih, mw - 2 * pad, mh - 2 * pad);
  s.addImage({ path: file, x: x + (mw - f.w) / 2, y: y + (mh - f.h) / 2, w: f.w, h: f.h, altText: name, objectName: name });
}
function badge(s, data, x, y, d, color, name) {
  s.addShape(pres.shapes.OVAL, { x, y, w: d, h: d, fill: { color }, line: { color }, objectName: name + " circle" });
  const p = d * 0.24; s.addImage({ data, x: x + p, y: y + p, w: d - 2 * p, h: d - 2 * p, objectName: name + " icon", altText: name });
}
function numBadge(s, n, x, y, d, color, name) {
  s.addShape(pres.shapes.OVAL, { x, y, w: d, h: d, fill: { color }, line: { color }, objectName: name });
  T(s, String(n), { x, y, w: d, h: d, align: "center", valign: "middle", bold: true, fontSize: d > 0.5 ? 18 : 13, color: C.background1, objectName: name + " number" });
}
function card(s, x, y, w, h, name, fill = C.background2) {
  s.addShape(pres.shapes.ROUNDED_RECTANGLE, { x, y, w, h, rectRadius: 0.08, fill: { color: fill }, line: { color: fill }, objectName: name });
}
function bullets(items, size = 15) {
  return items.map((t, i) => {
    const runs = Array.isArray(t) ? t : [{ text: t }];
    return runs.map((r, j) => ({ text: r.text, options: Object.assign({ bullet: j === 0 ? { indent: 16 } : undefined, fontSize: size, breakLine: j === runs.length - 1 && i < items.length - 1, paraSpaceAfter: 6 }, r.options || {}) }));
  }).flat();
}

(async () => {
  const I = {
    book: await icon(fa.FaBook), users: await icon(fa.FaUsers), list: await icon(fa.FaListUl),
    sitemap: await icon(fa.FaSitemap), code: await icon(fa.FaCode), cubes: await icon(fa.FaCubes),
    exch: await icon(fa.FaExchangeAlt), undo: await icon(fa.FaUndoAlt), bookmark: await icon(fa.FaBookmark),
    clock: await icon(fa.FaClock), coins: await icon(fa.FaCoins), ban: await icon(fa.FaBan),
    user: await icon(fa.FaUserTie), idcard: await icon(fa.FaIdCard), layer: await icon(fa.FaLayerGroup),
    play: await icon(fa.FaPlay), bolt: await icon(fa.FaBolt), comments: await icon(fa.FaComments),
    bookDark: await icon(fa.FaBookOpen, "#" + HEX.amber),
  };

  const hdrCell = (t) => ({ text: t, options: { bold: true, color: C.background1, fill: { color: C.text2 } } });
  const tblOpts = (o) => Object.assign({ fontSize: 16, color: C.text1, valign: "middle", border: { type: "solid", pt: 1, color: C.background2 }, fill: { color: C.background1 }, margin: [0.05, 0.15, 0.05, 0.15] }, o);
  // icon-in-circle + bold label + short line (the deck's repeating motif)
  function point(s, ic, h, d, x, y, w, color, name) {
    badge(s, ic, x, y, 0.7, color, name);
    T(s, h, { x: x + 0.95, y: y - 0.02, w: w - 0.95, h: 0.4, bold: true, fontSize: 18, color: C.text2 });
    if (d) T(s, d, { x: x + 0.95, y: y + 0.4, w: w - 0.95, h: 0.45, fontSize: 15, color: C.accent6 });
  }
  function numPoint(s, n, h, d, x, y, w, name) {
    numBadge(s, n, x, y, 0.55, C.accent1, name);
    T(s, h, { x: x + 0.8, y: y - 0.04, w: w - 0.8, h: 0.4, bold: true, fontSize: 18, color: C.text2 });
    if (d) T(s, d, { x: x + 0.8, y: y + 0.36, w: w - 0.8, h: 0.45, fontSize: 15, color: C.accent6 });
  }

  // ===== 1. Title =====
  pres.addSection({ title: "Introduction" });
  let s = pres.addSlide({ masterName: "TITLE", sectionTitle: "Introduction" });
  s.addText("Library Management System", { placeholder: "title" });
  s.addText("Object-oriented analysis, design and partial implementation", { placeholder: "body" });
  T(s, "The University of Texas at Dallas  ·  CS4376.001  ·  Final Project", { x: M, y: 6.5, w: 8, h: 0.4, fontSize: 14, color: C.background2 });
  s.addImage({ data: I.bookDark, x: 9.9, y: 2.4, w: 2.6, h: 2.6, objectName: "Title book icon", altText: "Open book" });
  s.addNotes("Introduce the team; each member says which part they cover.\n\nOne-line pitch: we took the library requirements through the full OOA&D pipeline (requirements, use cases, domain model, SSDs, contracts, interaction diagrams, design class diagram) and implemented three core use cases in C# that match the design.");

  // ===== 2. Roadmap =====
  s = pres.addSlide({ masterName: "CONTENT", sectionTitle: "Introduction" });
  s.addText("From requirements to running code", { placeholder: "title" });
  const steps = ["Requirements", "Use cases", "Domain model", "SSDs and contracts", "Interaction diagrams", "Class diagram", "Code"];
  const sw = (W - 2 * M) / steps.length;
  steps.forEach((h, i) => {
    const x = M + i * sw, cx = x + sw / 2;
    if (i < steps.length - 1) s.addShape(pres.shapes.LINE, { x: cx, y: 3.4, w: sw, h: 0, line: { color: C.background2, width: 3 }, objectName: `Roadmap connector ${i + 1}` });
    numBadge(s, i + 1, cx - 0.45, 2.95, 0.9, i === steps.length - 1 ? C.accent1 : C.text2, `Roadmap step ${i + 1}`);
    T(s, h, { x: x + 0.05, y: 4.15, w: sw - 0.1, h: 0.8, align: "center", bold: true, fontSize: 16, color: C.text2 });
  });
  s.addNotes("Map of the talk; mirrors the assignment's deliverables. Each artifact feeds the next, and the diagrams shown later are the ones the code was written from, so class and method names carry straight through.\n\nSuggested speaker split for 5 people (adjust to who did what):\n1. Problem and requirements (slides 3-4)\n2. Use cases, domain model, SSDs, contracts (slides 5-8)\n3. Architecture and class diagram (slides 9-11)\n4. Interaction diagrams and GRASP (slides 12-15)\n5. Implementation, demo, lessons (slides 16-20)");

  // ===== 3. Problem & scope =====
  pres.addSection({ title: "Requirements" });
  s = pres.addSlide({ masterName: "CONTENT", sectionTitle: "Requirements" });
  s.addText("The problem: a library's circulation desk", { placeholder: "title" });
  const stats = [["106", "functional requirements"], ["20", "use cases"], ["2", "actors"], ["3", "use cases built"]];
  const cw = (W - 2 * M - 3 * 0.35) / 4;
  stats.forEach(([n, l], i) => {
    const x = M + i * (cw + 0.35), hot = i === 3;
    card(s, x, 2.1, cw, 3.1, `Stat card ${i + 1}`, hot ? C.text2 : C.background2);
    T(s, n, { x: x + 0.35, y: 2.45, w: cw - 0.7, h: 1.4, fontSize: 72, bold: true, fontFace: THEME.headFontFace, color: hot ? C.accent1 : C.text2 });
    T(s, l, { x: x + 0.35, y: 4.0, w: cw - 0.7, h: 0.8, fontSize: 20, color: hot ? C.background1 : C.text2 });
  });
  s.addNotes("Members search, borrow, return and reserve; librarians manage the catalog and members. The assignment stresses design quality over a finished app.\n\nWe refined the 17 seed requirements into 106 numbered functional requirements and 17 non-functional requirements (docs/requirements), with every assumption in the decision log.\n\nActors: Member and Librarian. The three implemented use cases: Borrow, Return, Reserve.\n\nTop NFR priorities: security, usability, and consistency (a failed operation leaves records unchanged).");

  // ===== 4. Key policies =====
  s = pres.addSlide({ masterName: "CONTENT", sectionTitle: "Requirements" });
  s.addText("Policies that shaped the design", { placeholder: "title" });
  s.addTable([
    [hdrCell("Item type"), hdrCell("Loan period"), hdrCell("Daily fine")],
    ["Book", "21 days", "$0.25"], ["Audiobook", "14 days", "$0.10"], ["DVD", "7 days", "$0.50"],
  ], tblOpts({ x: M, y: 2.3, w: 5.6, colW: [2.0, 1.8, 1.8], rowH: 0.7, fontSize: 18 }));
  [[I.user, "Librarians run checkout"], [I.ban, "Max 5 active loans"], [I.bookmark, "First come, first served holds"], [I.clock, "72-hour hold window"]]
    .forEach(([ic, h], i) => point(s, ic, h, null, 7.2, 2.0 + i * 1.15, 5.5, i % 2 ? C.accent2 : C.accent1, `Policy ${i + 1}`));
  s.addNotes("From the decision log (docs/requirements/0. Product Owner Decision and Assumption Log.md).\n\n- Only librarians process checkouts and returns, so the Librarian is the primary actor of Borrow and Return. Members self-serve search, reservations and payments.\n- Eligibility: active account, no overdue items, no unpaid charges, under the limit of 5 loans.\n- Fines start the day after the due date and are capped at the title's replacement cost.\n- Loan periods, limits and the 30-day auto-suspension threshold are configurable without code changes, which pushed us toward a LibraryPolicy object.\n- A returned copy goes on a 72-hour hold for the earliest reservation; this drove the Reservation vs Hold split.");

  // ===== 5. Use cases =====
  pres.addSection({ title: "Analysis" });
  s = pres.addSlide({ masterName: "CONTENT", sectionTitle: "Analysis" });
  s.addText("Twenty use cases, three in focus", { placeholder: "title" });
  [[I.exch, "Borrow Item", "UC02"], [I.undo, "Return Item", "UC03"], [I.bookmark, "Reserve Item", "UC04"]].forEach(([ic, h, id], i) => {
    const w3 = (W - 2 * M - 2 * 0.35) / 3, x = M + i * (w3 + 0.35);
    card(s, x, 1.6, w3, 2.6, `Core use case ${id}`, C.text2);
    badge(s, ic, x + 0.4, 1.95, 0.85, C.accent1, `${h} icon`);
    T(s, h, { x: x + 0.4, y: 3.0, w: w3 - 0.8, h: 0.55, bold: true, fontSize: 24, color: C.background1, fontFace: THEME.headFontFace });
    T(s, id, { x: x + 0.4, y: 3.55, w: w3 - 0.8, h: 0.4, fontSize: 15, color: C.accent1 });
  });
  T(s, "17 more use cases", { x: M, y: 4.5, w: 6, h: 0.4, bold: true, fontSize: 16, color: C.text2 });
  [["5", "Self-service"], ["4", "Member admin"], ["6", "Catalog admin"], ["2", "Other circulation"]].forEach(([n, l], i) => {
    const w4 = (W - 2 * M - 3 * 0.3) / 4, x = M + i * (w4 + 0.3);
    card(s, x, 5.0, w4, 1.5, `Other use cases ${i + 1}`);
    T(s, n, { x: x + 0.3, y: 5.1, w: 0.9, h: 1.3, fontSize: 44, bold: true, fontFace: THEME.headFontFace, color: C.text2, valign: "middle" });
    T(s, l, { x: x + 1.2, y: 5.1, w: w4 - 1.45, h: 1.3, fontSize: 16, color: C.accent6, valign: "middle" });
  });
  s.addNotes("All 20 are in docs/use-cases. Borrow, Return and Reserve are fully dressed (stakeholders, guarantees, main scenario, extensions) and are the ones we implemented.\n\nThe rest: self-service (Search Catalog, View Reservations, View Borrowed Items, View Member Account, Pay Charges); member admin (Register, Update, Suspend, Reactivate); catalog admin (add/update/remove title and copy); other circulation (Cancel Reservation, Declare Item Lost).\n\nOne extension worth mentioning: Borrow 6b, where the copy is on hold for this member, so checkout is allowed and fulfils the reservation.");

  // ===== 6. Domain model =====
  s = pres.addSlide({ masterName: "CONTENT", sectionTitle: "Analysis" });
  s.addText("Domain model", { placeholder: "title" });
  framedImage(s, D("01-domain-model.jpg"), 842, 902, M, 1.35, 5.6, 5.5, "Domain model diagram");
  [["Title vs copy", "What you search for vs what you carry out"], ["Reservation vs hold", "A place in line vs a copy set aside"], ["Loan", "Joins member, copy and librarian"]]
    .forEach(([h, d], i) => numPoint(s, i + 1, h, d, 6.9, 2.0 + i * 1.4, 5.8, `Concept ${i + 1}`));
  s.addNotes("Walk the diagram: catalog side (LibraryTitle with Book, Audiobook, DVD; PhysicalCopy), member side (Member, Suspension, Payment), and the transactions joining them (Loan, Reservation, Hold, Charge).\n\nKey insight: the assignment says 'item', but there are two things: the title someone searches for and the copy someone carries out. Reservations attach to titles; loans and holds attach to copies. A hold ties a specific copy to a reservation for 72 hours.\n\nCharges (fines, replacement fees) hang off a Loan; one Payment settles one or more charges.");

  // ===== 7. SSDs =====
  s = pres.addSlide({ masterName: "CONTENT", sectionTitle: "Analysis" });
  s.addText("System sequence diagrams", { placeholder: "title" });
  const ssdW = (W - 2 * M - 2 * 0.3) / 3;
  [["ssd-1.png", "Borrow"], ["ssd-2.png", "Return"], ["ssd-3.png", "Reserve"]].forEach(([f, l], i) => {
    const x = M + i * (ssdW + 0.3);
    framedImage(s, path.join(SCR, "img", f), 1760, 1320, x, 2.0, ssdW, ssdW * 0.75 + 0.24, `SSD ${l}`);
    T(s, l, { x, y: 2.0 + ssdW * 0.75 + 0.4, w: ssdW, h: 0.45, align: "center", bold: true, fontSize: 18, color: C.text2 });
  });
  s.addNotes("SSDs treat the system as a black box: only the events the actor sends and what comes back.\n\nBorrow and Return are session-based: start a session, identify several copies, confirm once. Operations: startCheckoutSession, identifyMember, identifyCopy, confirmCheckoutSession; startCheckinSession, identifyCopy, assessReturn, confirmReturn. Reserve is a single reserveItem request.\n\nCheck the captions match the page order of docs/diagrams/04-SSD-ReserveReturnBorrow.pdf.");

  // ===== 8. Operation contracts =====
  s = pres.addSlide({ masterName: "CONTENT", sectionTitle: "Analysis" });
  s.addText("Operation contracts", { placeholder: "title" });
  [[I.bookmark, "placeReservation", "Creates a pending Reservation in the title's queue"], [I.exch, "checkoutItem", "Creates a Loan; copy becomes Checked Out"], [I.undo, "processReturn", "Closes the Loan; late fine, or hold for the next reservation"]]
    .forEach(([ic, sig, d], i) => {
      const ow = (W - 2 * M - 2 * 0.35) / 3, x = M + i * (ow + 0.35);
      card(s, x, 2.0, ow, 4.2, `Contract card ${i + 1}`);
      badge(s, ic, x + 0.4, 2.4, 0.85, C.text2, `Contract ${i + 1}`);
      T(s, sig + "()", { x: x + 0.4, y: 3.6, w: ow - 0.8, h: 0.5, bold: true, fontSize: 18, color: C.text2, fontFace: "Courier New" });
      T(s, d, { x: x + 0.4, y: 4.25, w: ow - 0.8, h: 1.4, fontSize: 16, color: C.accent6 });
    });
  s.addNotes("Contracts state preconditions and postconditions in terms of domain objects (instances created, attributes changed, associations formed). Full text in docs/operation contracts.\n\n- placeReservation(memberID, titleID): pre member active, title exists. Post: Reservation r created, timestamp and queue position set, linked to Member and LibraryTitle.\n- checkoutItem(memberID, copyID, librarianID): pre member active, copy Available. Post: Loan created with checkout date, due date and fine rate from policy; copy Checked Out; linked to Member, Librarian, PhysicalCopy.\n- processReturn(copyID, librarianID, condition): pre copy has an active loan. Post: loan completed and return date set; if late a Late Fine Charge is created; if the title has reservations a Hold is created and the copy goes On Hold, otherwise Available.\n\nprocessReturn is how requirement 17 ('handle the reservation when an item becomes available') is met.");

  // ===== 9. Section: Design =====
  pres.addSection({ title: "Design" });
  s = pres.addSlide({ masterName: "SECTION", sectionTitle: "Design" });
  s.addText("Object design", { placeholder: "title" });
  s.addText("Responsibilities and collaborations", { placeholder: "body" });
  badge(s, I.sitemap, 0.9, 2.75, 1.3, C.accent1, "Design section");

  // ===== 10. Layers =====
  s = pres.addSlide({ masterName: "CONTENT", sectionTitle: "Design" });
  s.addText("Four layers, one direction", { placeholder: "title" });
  const layers = [["Controllers", "Receive system events", C.text2], ["Application", "Coordinate each use case", C.accent3], ["Domain", "Business rules and data", C.accent2], ["Infrastructure", "Storage behind repositories", C.accent6]];
  layers.forEach(([n, why, col], i) => {
    const y = 1.5 + i * 1.3;
    s.addShape(pres.shapes.ROUNDED_RECTANGLE, { x: M + 1.2, y, w: 3.4, h: 1.0, rectRadius: 0.08, fill: { color: col }, line: { color: col }, objectName: `Layer ${n}` });
    T(s, n, { x: M + 1.2, y, w: 3.4, h: 1.0, align: "center", valign: "middle", bold: true, fontSize: 20, color: C.background1 });
    T(s, why, { x: M + 5.0, y, w: 6.0, h: 1.0, valign: "middle", fontSize: 20, color: C.text2 });
  });
  s.addShape(pres.shapes.DOWN_ARROW, { x: M, y: 1.5, w: 0.6, h: 4.9, fill: { color: C.background2 }, line: { color: C.background2 }, objectName: "Dependency direction arrow" });
  s.addNotes("This layering is the backbone of the design class diagram and the code's folders. Dependencies point downward only.\n\n- Controllers: CheckoutController, CheckinController, ReservationController (GRASP Controller).\n- Application: CheckoutSession, CheckinSession, ReservationService, LoanFactory, and the Result/Failure objects.\n- Domain: Member, LibraryTitle, PhysicalCopy, Loan, Reservation, Hold, Charge, LibraryPolicy.\n- Infrastructure: Member, PhysicalCopy, LibraryTitle and Reservation repositories.\n\nDomain objects know nothing about the UI (NFR 2.4.2-01); the CLI is a thin driver over the controllers.");

  // ===== 11. DCD =====
  s = pres.addSlide({ masterName: "CONTENT", sectionTitle: "Design" });
  s.addText("Design class diagram", { placeholder: "title" });
  framedImage(s, D("08-DesignClassDiagram.jpg"), 2926, 2517, M, 1.3, 7.4, 5.55, "Design class diagram");
  [["Layers as regions", null], ["Stubs at the domain boundary", null], ["Enums referenced by name", null]]
    .forEach(([h], i) => numPoint(s, i + 1, h, null, 8.4, 2.3 + i * 1.2, 4.3, `DCD point ${i + 1}`));
  s.addNotes("Full diagram: docs/diagrams/08-DesignClassDiagram.jpg (zoom in during Q&A).\n\nNotation choices: the domain region got too busy with every cross-layer association, so application classes point at a slim stub of the domain class at the boundary. Enumerations (TitleStatus, CopyAvailability, LoanStatus, etc.) are listed separately and referenced by name in attribute types. Book, Audiobook and DVD generalize LibraryTitle.\n\nMultiplicities to highlight: Member 1 to 0..* Loan; PhysicalCopy 1 to 0..* Loan (loan history); Reservation 1 to 0..* Hold; Charge 1..* settled by Payment 0..1.");

  // ===== 12-14. Interaction diagrams =====
  const seq = [
    ["Borrow Item", "07.01-Sequence-BorrowItem.jpg", 1752, 2144, [["Member", "decides eligibility"], ["PhysicalCopy", "decides availability"], ["LoanFactory", "builds the Loan"]],
      "CheckoutController starts a CheckoutSession and finds the member and copies through repositories. Member.checkBorrowingEligibility() and PhysicalCopy.canCheckoutTo(member) answer the two questions. LoanFactory creates the Loan, pulling due date and fine rate from LibraryPolicy. If the copy was on hold for this member, ReservationService.fulfillReservation() closes the reservation.\n\nEligibility and availability are re-checked at confirm time, and each copy succeeds or fails on its own: CheckoutResult records both."],
    ["Return Item", "07.03-Sequence-ReturnItem.jpg", 1772, 1804, [["ProposedCheckin", "holds the assessment"], ["Loan", "closes and computes the fine"], ["ReservationService", "places the hold"]],
      "CheckinController creates a CheckinSession; each scanned copy becomes a ProposedCheckin with the librarian's condition assessment and effective return date. On confirm, Loan.completeReturn() sets the return date and calculateOverdueAmount() produces any fine. ReservationService.processReturnedCopy() puts the copy on hold for the earliest reservation, or makes it available.\n\nThis is where requirement 17 is met."],
    ["Reserve Item", "07.05-Sequence-ReserveItem.jpg", 1492, 1332, [["Member", "checks it can reserve"], ["ReservationService", "queues the request"], ["PhysicalCopy", "held at once if free"]],
      "ReservationController resolves the member and title through repositories. Member.checkReservationEligibility(): active members can reserve even with borrowing restrictions. ReservationService creates the Reservation and adds it to the title's first-come, first-served queue; if a copy turns out to be available, assignHold() places it on hold immediately.\n\nCreation sits in ReservationService because it needs the whole queue for a title, which no single domain object owns.\n\nSmall diagram fix: the bottom lifeline label under LibraryTitleRepository reads ':MemberRepository'."],
  ];
  for (const [title, file, iw, ih, pts, notes] of seq) {
    s = pres.addSlide({ masterName: "CONTENT", sectionTitle: "Design" });
    s.addText(title, { placeholder: "title" });
    framedImage(s, D(file), iw, ih, M, 1.3, 6.2, 5.55, title + " sequence diagram");
    pts.forEach(([who, what], i) => numPoint(s, i + 1, who, what, 7.4, 2.2 + i * 1.35, 5.3, `${title} point ${i + 1}`));
    s.addNotes(`Diagram: docs/diagrams/${file}. Trace the main path top to bottom, then point out the alt/opt fragments for failures.\n\n${notes}`);
  }

  // ===== 15. GRASP =====
  s = pres.addSlide({ masterName: "CONTENT", sectionTitle: "Design" });
  s.addText("GRASP in our design", { placeholder: "title" });
  const g = [["Information Expert", "Member checks its own eligibility"], ["Creator", "LoanFactory creates Loan"], ["Controller", "One controller per use case"], ["Pure Fabrication", "Repositories and services"], ["Low Coupling", "Domain never sees the UI"], ["Protected Variation", "LibraryPolicy holds the rules"]];
  const gw = (W - 2 * M - 2 * 0.35) / 3;
  g.forEach(([p, ex], i) => {
    const x = M + (i % 3) * (gw + 0.35), y = 1.6 + Math.floor(i / 3) * 2.5;
    card(s, x, y, gw, 2.2, `GRASP ${p}`, i === 0 ? C.text2 : C.background2);
    T(s, p, { x: x + 0.35, y: y + 0.3, w: gw - 0.7, h: 0.5, bold: true, fontSize: 20, fontFace: THEME.headFontFace, color: i === 0 ? C.accent1 : C.text2 });
    T(s, ex, { x: x + 0.35, y: y + 1.1, w: gw - 0.7, h: 0.8, fontSize: 17, color: i === 0 ? C.background1 : C.accent6 });
  });
  s.addNotes("Talk through two or three in depth rather than all six.\n\n- Information Expert: Member knows its loans, charges and suspensions, so it decides eligibility. Likewise PhysicalCopy.canCheckoutTo(), Loan.calculateOverdueAmount(), Hold.isExpired().\n- Creator: LoanFactory has all the initializing data (member, copy, librarian, policy); ReservationService creates Reservation; Reservation creates its Hold.\n- Controller: CheckoutController, CheckinController, ReservationController.\n- Pure Fabrication: repositories, ReservationService, NotificationService, LoanFactory keep storage and cross-object coordination out of domain classes.\n- Low Coupling / High Cohesion: sessions talk to repositories and the factory; Session, Result and Failure objects each do one job.\n- Protected Variations: LibraryPolicy owns loan periods, fine rates and limits, so policy changes need no code change (NFR 2.4.1-04).\n\nPolymorphism we deliberately did not use for loan periods: subclass overrides would hard-code values that must be configurable at runtime.");

  // ===== 16. Section: Implementation =====
  pres.addSection({ title: "Implementation" });
  s = pres.addSlide({ masterName: "SECTION", sectionTitle: "Implementation" });
  s.addText("From design to code", { placeholder: "title" });
  s.addText("C# / .NET: Borrow, Return and Reserve", { placeholder: "body" });
  badge(s, I.code, 0.9, 2.75, 1.3, C.accent1, "Implementation section");

  // ===== 17. Mapping =====
  s = pres.addSlide({ masterName: "CONTENT", sectionTitle: "Implementation" });
  s.addText("UML maps one-to-one to code", { placeholder: "title" });
  s.addTable([
    [hdrCell("UML"), hdrCell("C#")],
    ["Class", "Class, same name"],
    ["Operation", "Public method"],
    ["0..* association", "Collection field"],
    ["Generalization", "Subclass"],
    ["<<enumeration>>", "enum"],
  ], tblOpts({ x: M, y: 1.7, w: 6.4, colW: [3.2, 3.2], rowH: 0.72, fontSize: 18 }));
  [[I.cubes, "LibrarySystem", "Domain and design classes"], [I.play, "LibrarySystem.Cli", "Console driver"], [I.bolt, "LibrarySystem.Tests", "Use case tests"]]
    .forEach(([ic, n, d], i) => point(s, ic, n, d, 7.7, 1.8 + i * 1.45, 5.0, i === 0 ? C.accent1 : C.accent2, `Project ${n}`));
  s.addNotes("Solution: LibrarySystem.slnx with three projects. The class library mirrors the DCD regions (Controllers, Application, Domain, Infrastructure). The CLI stands in for the web UI.\n\nAlso: attributes become private fields or read-only properties, and each sequence-diagram message is a method call in the same order.\n\nConfirm project contents and test count against the final implementation before presenting.\n\nGood moment to open Loan side by side with the DCD: fields checkoutDate, dueDate, returnDate, dailyFineRate, status; methods completeReturn and calculateOverdueAmount.");

  // ===== 18. Code walkthrough =====
  s = pres.addSlide({ masterName: "CONTENT", sectionTitle: "Implementation" });
  s.addText("One message, diagram to code", { placeholder: "title" });
  card(s, M, 1.6, 4.7, 4.6, "Diagram excerpt card");
  T(s, ["session.confirm()", "  member.checkBorrowingEligibility()", "  copy.canCheckoutTo(member)", "  loanFactory.createLoan(...)", "  result.addSuccess(loan)"].join("\n"), { x: M + 0.25, y: 1.95, w: 4.3, h: 4.0, fontSize: 13, fontFace: "Courier New", color: C.text2, lineSpacingMultiple: 1.4 });
  s.addShape(pres.shapes.RIGHT_ARROW, { x: 5.5, y: 3.6, w: 0.7, h: 0.6, fill: { color: C.accent1 }, line: { color: C.accent1 }, objectName: "Diagram to code arrow" });
  card(s, 6.4, 1.6, W - M - 6.4, 4.6, "Code card", C.text2);
  T(s, [
    "foreach (var copy in proposedCopies) {",
    "  bool ok = member.CheckBorrowingEligibility()",
    "         && copy.CanCheckoutTo(member);",
    "  if (!ok) {",
    "    result.AddFailure(copy, reason);",
    "    continue;",
    "  }",
    "  var loan = loanFactory.CreateLoan(",
    "      member, copy, librarian, today);",
    "  result.AddSuccess(loan);",
    "}",
  ].join("\n"), { x: 6.7, y: 1.95, w: W - M - 7.0, h: 4.0, fontSize: 14, fontFace: "Courier New", color: C.background1 });
  s.addNotes("Every arrow in the Borrow sequence diagram becomes a method call, in the same order, on the same object.\n\nThe code shown is a sketch based on the DCD. Replace it with the real CheckoutSession.Confirm() body from the implementation before presenting.");

  // ===== 19. Demo =====
  s = pres.addSlide({ masterName: "CONTENT", sectionTitle: "Implementation" });
  s.addText("Live demo", { placeholder: "title" });
  const demos = [[I.bookmark, "Reserve", "A title with no copies free"], [I.undo, "Return", "Copy goes on hold"], [I.exch, "Borrow", "Reservation fulfilled"]];
  const dw = 3.3, gap = (W - 2 * M - 3 * dw) / 2;
  demos.forEach(([ic, h, d], i) => {
    const x = M + i * (dw + gap);
    if (i < 2) s.addShape(pres.shapes.RIGHT_ARROW, { x: x + dw + gap / 2 - 0.35, y: 3.55, w: 0.7, h: 0.55, fill: { color: C.background2 }, line: { color: C.background2 }, objectName: `Demo arrow ${i + 1}` });
    card(s, x, 2.0, dw, 3.6, `Demo ${h}`);
    badge(s, ic, x + dw / 2 - 0.55, 2.4, 1.1, C.accent1, `Demo ${h} icon`);
    T(s, h, { x: x + 0.2, y: 3.75, w: dw - 0.4, h: 0.55, align: "center", bold: true, fontSize: 24, fontFace: THEME.headFontFace, color: C.text2 });
    T(s, d, { x: x + 0.2, y: 4.35, w: dw - 0.4, h: 0.8, align: "center", fontSize: 16, color: C.accent6 });
  });
  s.addNotes("Run: dotnet run --project src/LibrarySystem.Cli with seeded data. One story through all three use cases:\n1. Reserve a title whose copies are all checked out: show queue position.\n2. Return one of those copies (late, to show a fine): copy goes On Hold for the reserving member.\n3. Borrow that copy for the same member: reservation fulfilled, 21-day due date for a book.\n\nOptional failure cases: a member at the 5-loan limit is rejected with a reason; a duplicate reservation is rejected.\n\nBackup if the demo fails: dotnet test and show the test names.\n\nAdjust to whatever the final CLI supports.");

  // ===== 20. Challenges =====
  pres.addSection({ title: "Wrap-up" });
  s = pres.addSlide({ masterName: "CONTENT", sectionTitle: "Wrap-up" });
  s.addText("Challenges and design changes", { placeholder: "title" });
  [["“Item” meant two things", "Split into title and copy"], ["Batch checkout at the desk", "Sessions and result objects"], ["Rules had to be configurable", "Policy object over subclasses"], ["Class diagram overload", "Boundary stubs and named enums"]]
    .forEach(([h, d], i) => {
      const cw2 = (W - 2 * M - 0.35) / 2, x = M + (i % 2) * (cw2 + 0.35), y = 1.6 + Math.floor(i / 2) * 2.4;
      card(s, x, y, cw2, 2.05, `Challenge ${i + 1}`);
      numPoint(s, i + 1, h, d, x + 0.4, y + 0.6, cw2 - 0.8, `Challenge badge ${i + 1}`);
    });
  s.addNotes("- Title vs copy: splitting LibraryTitle from PhysicalCopy early made reservations, holds and loan history fall into place.\n- Batch checkout: use cases became session-based; Session and Result objects mean one failed copy doesn't fail the batch.\n- Configurable rules: per-type loan periods and fines moved into LibraryPolicy so librarians can change them without code.\n- DCD overload: the domain region got too busy, so we used boundary stubs and referenced enumerations by name.\n\nAll assumptions (fines, holds, suspension, lost items) are in the decision log. Mention any peer-review feedback and what changed, plus any design changes made during implementation and whether the diagrams were updated.");

  // ===== 21. Close =====
  s = pres.addSlide({ masterName: "TITLE", sectionTitle: "Wrap-up" });
  s.addText("Questions?", { placeholder: "title" });
  s.addText("Thank you", { placeholder: "body" });
  s.addImage({ data: await icon(fa.FaComments, "#" + HEX.amber), x: 9.9, y: 2.4, w: 2.6, h: 2.6, objectName: "Questions icon", altText: "Speech bubbles" });
  s.addNotes("Recap: we carried the library requirements through every OOA&D artifact and implemented Borrow, Return and Reserve so the classes, methods and collaborations match the UML.\n\nKeep the DCD and sequence diagrams open in another window for questions.");

  require("fs").mkdirSync(path.dirname(OUT), { recursive: true });
  await pres.writeFile({ fileName: OUT });
  await applyTheme(OUT, THEME);
  console.log("wrote", OUT);
})().catch((e) => { console.error(e); process.exit(1); });
