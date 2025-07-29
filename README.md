# FastSpring Unity Integration Example

This repository contains all components necessary to run the [FastSpring](https://fastspring.com/) powered checkout flow with Unity and a secure web layer.

## Project Structure

- [`Backend`](Backend/README.md) — Contains the backend code to integrate securely FastSpring and UGS.
- [`WebCode`](WebCode/README.md) — Contains the secure checkout implementation and frontend code.
- [`Unity`](Unity/README.md) — Unity project that demo the FastSpring store, handles authentication, deep linking, and post-purchase update.

## Prerequisites
### FastSpring account configuration
- Go to [FastSpring](https://fastspring.com/) and create an account.
- Go to Catalog > Products and create a new product. Using the example in this PoC our product will be called `coinpack-150`.
- Go to Checkouts > Embedded Checkouts and create an embedded store. Assign a name and note it.
- Once your Checkout store is configured, go to Products and assign your previously created product to the store under `Main Products`
- Go to Developer Tools > Store Builder Library and submit there your public certificate. A way of generating public/private certs can be found [here](https://github.com/SamuraiCoder/FastSpringPOC/blob/main/WebCode/certs/how_to_generate_certs.txt)
- Configure your webhook under Developer Tools > Webhooks > Configuration > Add Webhook
  - Url: endpoint of your public webhook.
  - Events: order completed. 

### Unity Gaming Services account

We will be using Unity Gaming Services to:
- [Authentication](https://docs.unity.com/ugs/manual/authentication/manual/overview) to login and authenticate users
- [Economy](https://docs.unity.com/ugs/manual/economy/manual) to manage players economy
- [Cloud Code](https://docs.unity.com/ugs/manual/cloud-code/manual) to safely grant items/currencies to players

Alternatively you can use your own backend or thirdparty solution to handle both the login and economy part of this example.
### AWS account
For this example, we will be using [AWS](https://aws.amazon.com/) to host both our backend and our web page. 

Alternatively you can use any other provider you feel more comfortable with.
# fsBuilds-iOS-Steering
