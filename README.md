# FastSpring Unity Integration

This repository contains all components necessary to run the [FastSpring](https://fastspring.com/) powered checkout flow with Unity and a secure web layer.

## Project Structure

- [`Backend`](Backend/README.md) — Contains the backend code to integrate securely FastSpring and connects to c.
- [`WebCode`](WebCode/README.md) — Contains the secure checkout implementation and frontend code.
- [`Unity`](Unity/README.md) — Unity project that demo the [FastSpring](https://fastspring.com/) store, handles authentication, deep linking, and post-purchase update.

## Prerequisites
### FastSpring account
TBD
### Unity Gaming Services account

We will be using Unity Gaming Services to:
- [Authentication](https://docs.unity.com/ugs/manual/authentication/manual/overview) to login and authenticate users
- [Economy](https://docs.unity.com/ugs/manual/economy/manual) to manage players economy
- [Cloud Code](https://docs.unity.com/ugs/manual/cloud-code/manual) to safely grant items/currencies to players

Alternatively you can use your own backend or thirdparty solution to handle both the login and economy part of this example.
### AWS account
For this example, we will be using [AWS](https://aws.amazon.com/) to host both our backend and our web page. 

Alternatively you can use any other provider you feel more comfortable with.