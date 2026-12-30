document.querySelectorAll("[data-search-suggestions]")
    .forEach(container => {

        const input = container.querySelector("input");
        const results = container.querySelector(
            "[data-search-results]"
        );
        const status = container.querySelector(
            "[data-search-status]"
        );

        let timer;
        let controller;
        let requestId = 0;

        function clearResults() {
            results.replaceChildren();
            results.hidden = true;
            status.textContent = "";
        }

        function cancelSearch() {
            clearTimeout(timer);
            controller?.abort();
            requestId++;
        }

        input.addEventListener("input", () => {

            cancelSearch();
            clearResults();

            const query = input.value.trim();

            if (query.length < 2) {
                return;
            }

            const currentRequest = requestId;

            timer = setTimeout(() => {
                searchProducts(query, currentRequest);
            }, 300);
        });

        async function searchProducts(query, currentRequest) {

            controller = new AbortController();

            status.textContent = "Пошук...";

            try {
                const url = new URL(
                    container.dataset.suggestionsUrl,
                    window.location.origin
                );

                url.searchParams.set("q", query);

                const response = await fetch(url, {
                    signal: controller.signal
                });

                if (!response.ok) {
                    throw new Error("Search request failed");
                }

                const products = await response.json();

                if (currentRequest !== requestId) {
                    return;
                }

                renderProducts(products);
            }
            catch (error) {

                if (error.name === "AbortError" ||
                    currentRequest !== requestId) {
                    return;
                }

                clearResults();

                status.textContent =
                    "Не вдалося завантажити підказки.";
            }
        }

        function renderProducts(products) {

            clearResults();

            if (products.length === 0) {

                status.textContent =
                    "Товарів не знайдено.";

                return;
            }

            products.forEach(product => {

                const item = document.createElement("li");

                const link = document.createElement("a");
                link.href = product.url;

                link.className =
                    "d-flex align-items-center gap-3 p-2 text-decoration-none";

                const image = document.createElement("img");

                image.src = product.imageUrl;
                image.alt = product.name;
                image.width = 50;
                image.height = 50;

                const information = document.createElement("div");

                const name = document.createElement("strong");
                name.textContent = product.name;

                const article = document.createElement("div");
                article.textContent = product.articleNumber;

                const price = document.createElement("div");
                price.textContent =
                    Number(product.price).toFixed(2) + " $";

                information.append(name, article, price);

                link.append(image, information);

                item.appendChild(link);

                results.appendChild(item);
            });

            results.hidden = false;

            status.textContent =
                `Знайдено підказок: ${products.length}`;
        }

        container.addEventListener("keydown", event => {

            if (event.key === "Escape") {

                cancelSearch();
                clearResults();
                input.focus();
            }
        });

        document.addEventListener("click", event => {

            if (!container.contains(event.target)) {

                cancelSearch();
                clearResults();
            }
        });
    });