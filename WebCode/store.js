window.addEventListener("DOMContentLoaded", () => {
    const urlParams = new URLSearchParams(window.location.search);
    const product = urlParams.get("product");
    const token = urlParams.get("token");
    const returnUrl = urlParams.get("returnUrl");

    if (!product || !token) {
        document.getElementById("fsc-embedded-checkout-container").innerHTML = `
            <p>Missing product or userId in URL parameters.</p>
        `;
        return;
    }

    // Define product display info
    const validProducts = {
        "coinpack-200": {
            title: "Coin Pack 200",
            subtitle: "+ 20 Bonus Coins",
            image: "img/coin-webshop.png"
        },
        "coinpack-500": {
            title: "MEGA 100",
            subtitle: "Coin Pack + 50 Bonus Coins",
            image: "img/coin-webshop.png"
        }
    };

    const productData = validProducts[product];
    const header = document.getElementById("checkout-header");


    if (productData && header) {
        header.innerHTML = `
        <img src="${productData.image}" alt="Coins" />
        <h1>${productData.title}</h1>
        <p>${productData.subtitle}</p>
    `;
    }

    // Push the embedded checkout
    fastspring.builder.push({
        products: [{ path: product }],
        tags: { token },
        checkout: true,
        containerSelector: "#fsc-embedded-checkout-container"
    });

    //Callback to handle popup closure
    window.onFSPopupClosed = function(orderReference) {
        const container = document.getElementById("fsc-embedded-checkout-container");
        const header = document.getElementById("checkout-header");

        // Hide the header
        if (header) header.style.display = "none";

        if (orderReference && orderReference.reference) {
            const totalPrice = orderReference.total || "€0.00";

            container.innerHTML = `
            <div class="thankyou-overlay">
                <div class="thankyou-card">
                    <p class="thankyou-message">
                        Thank you for buying the<br>
                        <strong>MEGA 100 Coin Pack with<br>50 Bonus Coins!</strong>
                    </p>
                    <p class="thankyou-price">You have been charged<br>$<strong>${totalPrice}</strong> today</p>
                    <button class="return-btn" onclick="redirectBack()">Return to Game</button>
                </div>
            </div>
        `;
        } else {
            container.innerHTML = `
            <div class="thankyou-overlay">
                <div class="thankyou-card">
                    <h2>Purchase Cancelled</h2>
                    <p>No order was completed.</p>
                    <button class="return-btn" onclick="redirectBack()">Return to Game</button>
                </div>
            </div>
        `;
        }
    };

    // Redirect function
    window.redirectBack = function() {
        if (returnUrl) {
            window.location.href = returnUrl;
        }
    };
});