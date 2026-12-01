const root = document.documentElement;

const applyTheme = (dark: boolean) => {
	root.classList.toggle("dark", dark);

	try {
		localStorage.setItem("theme", dark ? "dark" : "light");
	} catch {}
};

document.querySelector("[data-theme-toggle]")?.addEventListener("click", () => {
	applyTheme(!root.classList.contains("dark"));
});

const autoDismiss = (scope: ParentNode) => {
	for (const el of scope.querySelectorAll("[data-auto-dismiss]")) {
		setTimeout(() => {
			el.classList.add("opacity-0");
			setTimeout(() => el.remove(), 200);
		}, 3500);
	}
};

autoDismiss(document);

document.body.addEventListener("htmx:afterSwap", (event: Event) => {
	if (event.target instanceof Element) {
		autoDismiss(event.target);
	}
});
