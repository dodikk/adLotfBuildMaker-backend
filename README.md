# About

The goal of this site is to help players of LotF video game (Lords of the Fallen 2023) to make theory crafting of their builds.

- back-end - .net10, Entity Framework, aspire
- front-end - vueJS

# License

MIT

# System Design

## Functional requirements

1. the anonymous user should be able to view all info of game wiki in the readonly mode.
2. the anonymous user should be able to theorycraft a build without saving
3. registersd users can create and edit their builds
4. all builds saved by users are visible to other users in readonly mode (a simplification for the first MVP)
5. registered users with admin permissions should be able to edit game wiki info (adding weapons, runes, descriptions, etc)

### out of scope features:

6. admin users can promote other registered users to have admin permissions
7. builds are private by default, users should be able to share the builds with other users (either with all users, or via access url)

## Non-functional requirements

TBD

## Estimates

According to SteamDB, the game has approx 1.6 million users max and around 4000 peak daily users.

- https://steamdb.info/app/1501750/charts/
- https://app.sensortower.com/vgi/game/lords-of-the-fallen

Assuming that 1.6M to be max audience for this site. It is very unlikely for non-players to do theorycrafting.

1. Assuming each registered user will have 10 builds on average.
2. Assuming build metadata size is 100kb max. that would be including:

- the user's description on build idea and leveling progression
- character stats spread
- links to their weapons, spells or cosumables, armor, etc

Total disk storage: `< 2TB`

```
  1.6*10^6 users * 100kb * 10 ~= 1.6*10^6 * 1Mb ~= 1.6 TB
```

Expecting a relatively low `< 1k writes/second` write activity (comparing to highload sites like social networks)

and a moderate read activity `< 10k reads/second`
TODO: calculate and guess the number more precisely if needed

## Scaling approach

```
A single PostgreSQL database instance
and vertical scaling
should be enough for normal usage
(when no ddos attack is happening)
```

So aspire project template should be sufficient for deployment
without major modifications.

Disclaimer: Social features (user friending, chats, etc) are out of scope.
They be implemented and scaled as a separate service.
