# Smartwyre Developer Test Instructions

You have been selected to complete our candidate coding exercise. Please follow the directions in this readme.

Clone, **DO NOT FORK**, this repository to your account on the online Git resource of your choosing (GitHub, BitBucket, GitLab, etc.). Your solution should retain previous commit history and you should utilize best practices for committing your changes to the repository.

You are welcome to use whatever tools you normally would when coding — including documentation, libraries, frameworks, or AI tools (such as ChatGPT or Copilot).

However, it is important that you fully understand your solution. As part of the interview process, we will review your code with you in detail. You should be able to:

- Explain the design choices you made.
- Walk us through how your solution works.
- Make modifications or extensions to your code during the review.

Please note: if your submission appears to have been generated entirely by an AI agent or another third party, without your own understanding or contribution, it will not meet our evaluation criteria.

# The Exercise

In the 'RebateService.cs' file you will find a method for calculating a rebate. At a high level the steps for calculating a rebate are:

 1. Lookup the rebate that the request is being made against.
 2. Lookup the product that the request is being made against.
 2. Check that the rebate and request are valid to calculate the incentive type rebate.
 3. Store the rebate calculation.

What we'd like you to do is refactor the code with the following things in mind:

 - Adherence to SOLID principles
 - Testability
 - Readability
 - Currently there are 3 known incentive types. In the future the business will want to add many more incentive types. Your solution should make it easy for developers to add new incentive types in the future.

We’d also like you to 
 - Add some unit tests to the Smartwyre.DeveloperTest.Tests project to show how you would test the code that you’ve produced 
 - Run the RebateService from the Smartwyre.DeveloperTest.Runner console application accepting inputs (either via command line arguments or via prompts is fine)

The only specific "rules" are:

- The solution must build
- All tests must pass

You are free to use any frameworks/NuGet packages that you see fit. You should plan to spend around 1 hour completing the exercise.

Feel free to use code comments to describe your changes. You are also welcome to update this readme with any important details for us to consider.

Once you have completed the exercise either ensure your repository is available publicly or contact the hiring manager to set up a private share.

# My Notes (Thomas)

## How to run it

```
dotnet test
dotnet run --project Smartwyre.DeveloperTest.Runner -- REBATE1 PRODUCT1 5
```

Leave off any of the arguments and it'll prompt you for them. The data stores are still the stubs from the original code and return empty objects, so the Runner will print `Success: False`. The unit tests are where the calculations actually get proven out.

## What I changed and why

- First thing I saw was the data stores getting newed up inside the method, so you couldn't test it. Pulled out interfaces and injected them.
- The old code checked if `rebate` was null *inside* a switch on `rebate.Incentive`, so a missing rebate just blew up. Moved the rebate and product null checks to the top and fail fast.
- Kept the name `RebateService`, though I'd call it `RebateCalculationService`. "Rebate service" reads like CRUD to me, this only calculates.
- Swapped the switch for a strategy pattern. One calculator class per incentive type, each one just does its validation and math. The service grabs the right one by incentive type. Adding a new type is a new class and one line of DI registration, the service doesn't change.
- Calculators are singletons since they're stateless. The data stores and service are scoped, because in real life the stores would be sitting on a DbContext.
- Added `[Flags]` to `SupportedIncentiveType` since it's already being used as flags.

## Honestly though

In real life I'd push back hard on this abstraction. I'd want to know if more rebate types are actually in the product pipeline before doing it. With only 3 types, this could have been cleaned up just fine with the switch left intact.

That isn't ideal and it isn't forward thinking, but abstractions have downsides too. Sometimes it's quicker for a dev to see everything in one place instead of digging through multiple files like you have to with this strategy setup. And the abstraction can ALWAYS be added later, when that actual new rebate type comes down the pipeline. The brief says more types are coming, so I went with the strategy here.

I also thought about making `Rebate` abstract with an overridable `Calculate` (polymorphism on the domain model). That makes more sense if the data store already handed back the right subclass, but it doesn't here, so you'd just end up moving the switch into the data store.

If each rebate already had its type stored as an enum in the db, the data layer could hand back the right subclass (`FixedRateRebate`, `AmountPerUom`, etc.) and that approach would work well. I've used that pattern in real life before.

I used Claude Code to help, same as I do professionally. The design calls and trade-offs above are mine and I'm happy to walk through any of it.
