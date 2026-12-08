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

const relativeTime = new Intl.RelativeTimeFormat(undefined, {
	numeric: "auto",
});

const units: [Intl.RelativeTimeFormatUnit, number][] = [
	["year", 31536000],
	["month", 2592000],
	["day", 86400],
	["hour", 3600],
	["minute", 60],
];

const formatRelative = (iso: string) => {
	const seconds = (Date.parse(iso) - Date.now()) / 1000;

	for (const [unit, size] of units) {
		if (Math.abs(seconds) >= size) {
			return relativeTime.format(Math.round(seconds / size), unit);
		}
	}

	return relativeTime.format(0, "second");
};

const applyRelativeTimes = (scope: ParentNode) => {
	for (const el of scope.querySelectorAll<HTMLTimeElement>(
		"time[data-relative]",
	)) {
		if (el.dateTime) {
			el.textContent = formatRelative(el.dateTime);
		}
	}
};

const syncReplyCount = () => {
	const list = document.querySelector(".comment-list");
	const label = document.querySelector("[data-reply-count]");

	if (!list || !label) {
		return;
	}

	const count = list.querySelectorAll("li").length;

	label.textContent = `${count} ${count === 1 ? "reply" : "replies"}`;
};

const copyCodes = (scope: ParentNode) => {
	for (const el of scope.querySelectorAll<HTMLElement>("[data-copy-codes]")) {
		el.addEventListener("click", async () => {
			await navigator.clipboard.writeText(el.dataset.copyCodes ?? "");

			const original = el.textContent;
			el.textContent = "Copied";
			setTimeout(() => {
				el.textContent = original;
			}, 1500);
		});
	}
};


const enhance = (scope: ParentNode) => {
	autoDismiss(scope);
	applyRelativeTimes(scope);
	syncReplyCount();
	copyCodes(scope);
};

enhance(document);

document.body.addEventListener("htmx:afterSwap", (event: Event) => {
	if (event.target instanceof Element) {
		enhance(event.target);
	}
});
