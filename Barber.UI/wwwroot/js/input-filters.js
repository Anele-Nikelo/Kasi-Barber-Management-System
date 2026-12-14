document.addEventListener("DOMContentLoaded", function () {
    const rules = {
        letters: v => v.replace(/[^\p{L}]/gu, ""),                 // first / last name
        name: v => v.replace(/[^\p{L}\s'\-]/gu, ""),            // nickname
        title: v => v.replace(/[^\p{L}\s'&\-.\/]/gu, ""),        // service name
        digits: v => v.replace(/\D/g, ""),                        // whole numbers
        phone: v => v.replace(/\D/g, "").slice(0, 10),
        money: v => {                                            // 123 or 123.45
            v = v.replace(/[^\d.]/g, "");
            const i = v.indexOf(".");
            if (i === -1) return v;
            return v.slice(0, i + 1) + v.slice(i + 1).replace(/\./g, "").slice(0, 2);
        }
    };

    document.querySelectorAll("[data-filter]").forEach(function (el) {
        const rule = rules[el.dataset.filter];
        if (!rule) return;

        function clean() {
            const before = el.value;
            const after = rule(before);
            if (before === after) return;
            const pos = Math.max(0, (el.selectionStart ?? after.length) - (before.length - after.length));
            el.value = after;
            el.setSelectionRange(pos, pos);
        }

        el.addEventListener("input", clean);
        clean();
    });
});