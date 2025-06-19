window.addEventListener("DOMContentLoaded", () => {
    const urlParams = new URLSearchParams(window.location.search);
    const product = urlParams.get("product");
    const token = urlParams.get("token");
    const returnUrl = urlParams.get("returnUrl");

    if (!product || !token) {
        document.getElementById("fsc-embedded-checkout-container").innerHTML = `
            <p>Missing product or token in URL parameters.</p>
        `;
        return;
    }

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

    // Step 1: Fetch secure payload
    fetch(`http://localhost:9001/secure-checkout?token=${encodeURIComponent(token)}&product=${encodeURIComponent(product)}`)
        .then(async (res) => {
            if (!res.ok) throw new Error(`Secure server error: ${res.status}`);
            const { securePayload } = await res.json();
            if (!securePayload) throw new Error("No securePayload returned.");

            // Step 2: Load FastSpring checkout securely
            const fsScript = document.getElementById("fsc-api");
            const accessKey = fsScript?.getAttribute("data-access-key");

            if (!accessKey) throw new Error("Missing FastSpring access key in HTML <script> tag.");

            fastspring.builder.secure({
                securePayload,
                accessKey,
                containerSelector: "#fsc-embedded-checkout-container"
            });
        })
        .catch(err => {
            console.error("Secure Checkout Failed:", err.message);
            document.getElementById("fsc-embedded-checkout-container").innerHTML = `
                <div class="error-box">
                    <h2>Checkout Unavailable</h2>
                    <p>${err.message}</p>
                </div>
            `;
        });

    // Step 3: Handle post-checkout popup closure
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
            window.location.href = returnUrl;
        }
    };
});