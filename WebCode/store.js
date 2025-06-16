window.addEventListener("DOMContentLoaded", () => {
    const urlParams = new URLSearchParams(window.location.search);
    const product = urlParams.get("product");
    const userId = urlParams.get("userId");

    const validProducts = {
        "coinpack-200": {
            name: "Coin Pack 200",
            description: "Get 200 coins to spend in the game.",
            image: "img/coin-webshop.png"
        },
        "coinpack-500": {
            name: "Coin Pack 500",
            description: "Get 500 coins to spend in the game.",
            image: "img/coin-webshop.png"
        }
    };

    const productData = validProducts[product];
    const container = document.getElementById("product-container");

    if (!productData) {
        container.innerHTML = "<p>Invalid product.</p>";
        return;
    }

    container.innerHTML = `
    <div class="product-box">
      <img src="${productData.image}" alt="${productData.name}" style="width: 100px;" />
      <h2>${productData.name}</h2>
      <p>${productData.description}</p>
      <button id="buy-button">Buy Now</button>
    </div>
  `;

    const buyBtn = document.getElementById("buy-button");
    buyBtn.addEventListener("click", () => {
        console.log("[FastSpring] Attempting popup checkout for:", product);

        const options = {
            products: [{ path: product }],
            checkout: true,
            tags: { userId }
        };

        fastspring.builder.push(options);
    });
});

function onFSPopupClosed(orderReference) {
    console.log("[FastSpring] onFSPopupClosed triggered. Order ref:", orderReference);

    const container = document.getElementById("product-container");

    if (orderReference && orderReference.id) {
        // Show a confirmation message
        container.innerHTML = `
            <div class="product-box">
                <h2>Thank you for your purchase!</h2>
                <p>Your order reference: <strong>${orderReference.reference}</strong></p>
                <p>You can now return to the game.</p>
            </div>
        `;

        const urlParams = new URLSearchParams(window.location.search);
        const returnUrl = urlParams.get("returnUrl");
        if (returnUrl) {
            console.log("[FastSpring] Redirecting to returnUrl:", returnUrl);
            window.location.href = returnUrl;
        }

    } else {
        container.innerHTML = `
            <div class="product-box">
                <h2>Purchase cancelled</h2>
                <p>No order was completed.</p>
            </div>
        `;
    }
}