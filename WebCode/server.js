const express = require("express");
const fs = require("fs");
const path = require("path");
const cors = require("cors");
const jwt = require("jsonwebtoken");

const app = express();
const PORT = 9001;

app.use(cors());

const privateKeyPath = path.join(__dirname, "certs", "privatekey.pem");
const privateKey = fs.readFileSync(privateKeyPath, "utf8");

app.get("/secure-checkout", (req, res) => {
    const { token: accessToken, product } = req.query;

    if (!accessToken || !product) {
        return res.status(400).json({ error: "Missing query parameters" });
    }

    const payload = {
        accessToken,
        product,
        timestamp: Date.now(),
        session: crypto.randomUUID()
    };

    try {
        // Sign JWT using RS256 (RSA SHA-256)
        const securePayload = jwt.sign(payload, privateKey, {
            algorithm: "RS256",
            expiresIn: "5m", // expires in 5 minutes
        });

        res.json({ securePayload });
    } catch (error) {
        console.error("Error signing JWT:", error);
        res.status(500).json({ error: "Could not create secure payload" });
    }
});

app.listen(PORT, () => {
    console.log(`✅ Secure checkout server running at http://localhost:${PORT}`);
});