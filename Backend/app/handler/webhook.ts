import * as ugs from "../utils/ugs";

export const handler = async (req) => {
  const body = JSON.parse(req.body);
  const events = body.events;

  if (!Array.isArray(events)) {
    return createResponse({ success: false }, 400);
  }

  let token;
  try {
    token = await ugs.tokenExchange()
  } catch (e) {
    return createResponse({ success: false, reason: "Error logging in UGS" }, 500);
  }

  try {
    for (const event of events) {
      const playerId = event.data.tags.playerId;

      const items = event.data.items;

      for (const item of items) {
        await ugs.virtualPurchase(token.accessToken, playerId, item.sku.toUpperCase());
      }
    }
  } catch (e) {
    return createResponse({ success: false, reason: "Error granting product in UGS" }, 500);
  }

  return createResponse({ success: true }, 200);
};

function createResponse(body: any, status: number) {
  return {
    "statusCode": status,
    "headers": {
      "Access-Control-Allow-Origin": "*",
      "Access-Control-Allow-Methods": "OPTIONS,POST,GET,PUT"
    },
    "body": JSON.stringify(body),
    "isBase64Encoded": false
  };
}