window.addEventListener("DOMContentLoaded", () => {
    const urlParams = new URLSearchParams(window.location.search);

    const product = urlParams.get("product");
    const securePayload = urlParams.get("securePayload");
    const secureKey = urlParams.get("secureKey");
    const returnUrl = urlParams.get("returnUrl");

    if (!product || !securePayload || !secureKey) {
        document.getElementById("fsc-embedded-checkout-container").innerHTML = `
            <p>Missing product or token in URL parameters.</p>
        `;
        return;
    }

    const validProducts = {
        "coinpack-150": {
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

    const decodedPayload = decodeURIComponent(securePayload);
    const decodedKey = decodeURIComponent(secureKey);

    // Step 1: Construct secure payload
    fastspring.builder.secure(decodedPayload, decodedKey);

    // Step 2: Handle post-checkout popup closure
    window.onFSPopupClosed = function(orderReference) {
        const container = document.getElementById("fsc-embedded-checkout-container");
        const header = document.getElementById("checkout-header");
        if (header) header.style.display = "none";

        if (orderReference && orderReference.reference) {
            const totalPrice = orderReference.total || "0.00";
            const currency = orderReference.currency || "USD"; // fallback

            container.innerHTML = `
              <div class="thankyou-overlay">
                <div class="thankyou-card">
                  <p class="thankyou-message">
                    Thank you for buying the<br>
                    <strong>MEGA 100 Coin Pack with<br>50 Bonus Coins!</strong>
                  </p>
                  <p class="thankyou-price">You have been charged<br><strong>${currency} ${totalPrice}</strong> today</p>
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

    // Step 4: Handle return
    window.redirectBack = function () {
        if (returnUrl) {
            window.location.href = returnUrl + "?amount=150";
        }
    };
});