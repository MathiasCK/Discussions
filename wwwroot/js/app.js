const root = document.documentElement;

document.querySelector("[data-theme-toggle]")?.addEventListener("click", () => {
  const dark = root.classList.toggle("dark");

  try {
    localStorage.setItem("theme", dark ? "dark" : "light");
  } catch { }
});

const autoDismiss = (scope) => {
  for (const el of scope.querySelectorAll("[data-auto-dismiss]")) {
    setTimeout(() => {
      el.classList.add("opacity-0");
      setTimeout(() => el.remove(), 200);
    }, 3500);
  }
};

autoDismiss(document);
document.body.addEventListener("htmx:afterSwap", (event) => autoDismiss(event.target));
