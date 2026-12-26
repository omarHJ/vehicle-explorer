# Decisions

## Backend

### Three projects

| Project          | What it holds                                                                  |
| ---------------- | ------------------------------------------------------------------------------ |
| `Application`    | The types and rules of the app. It knows nothing about NHTSA, HTTP or caching. |
| `Infrastructure` | The code that calls NHTSA, and the cache in front of it.                       |
| `Api`            | Routes, input validation and error responses.                                  |

The first version was one project. A single class read NHTSA's JSON types, cached the results and built the API's responses, so I split it. `Application` now has no reference to the other two projects. If NHTSA's types leaked into the rules again, the code would not compile.

I did not go all the way to DDD with entities, aggregates and repositories. The app only reads data, so they would add files without protecting anything. I kept the one part that helps: a `ModelYear` can only be created with a valid year, so the code that receives one never has to check it again.

### One interface for vehicle data

Everything asks `IVehicleCatalog` for data. `NhtsaVehicleCatalog` gets it from NHTSA (an adapter), and `CachedVehicleCatalog` wraps that and answers from memory when it can (a decorator). The cache or the data source can change without touching the rest. The tests use the same interface to put in a fake catalog.

### Every model shows its vehicle types

NHTSA's list of models does not say which type each model is. The only way to find out is to ask for the models of one type at a time. So the API asks for the make's types, then for the models of every type at the same time, and puts the answers together.

NHTSA can list one model under several types. The 2015 Ford F-250 is both a truck and an incomplete vehicle (a chassis that another company finishes). The API returns it once, with both types. Otherwise Ford 2015 would have 34 entries for 27 models.

### Answers are kept for 24 hours

This data hardly changes during a day. I use Microsoft's `HybridCache` because it also covers the moment when many users need the same list at once: it is loaded one time, and everyone waits for that one load. Failures are never stored, and the cache is limited to 50 MB.

### NHTSA can be slow or down

A call to NHTSA gets 6 seconds and one retry, with 14 seconds in total. Then the user gets a clear error: 504 when NHTSA was too slow, 502 when it failed. NHTSA sometimes sends an HTML error page with status 200, so the API checks the answer itself and not only the status.

### NHTSA blocks an address that calls too often

About 150 calls in 20 seconds got my address blocked for up to 20 minutes, and 45 quick clicks through the years used to send 180. Now at most 20 go out at once and then 2 per second. Up to 20 more wait, for 10 seconds at most, and any beyond that fail with a 502. If the user moves on, the waiting calls are never sent, so the same clicks send about 40.

A second try after a failure does not count towards this limit. Even if every call fails and is tried again, that is 120 calls in 20 seconds, so still fewer than the 150.

### Tests

The 33 tests do not call NHTSA. They cover what is most likely to go wrong: NHTSA's broken answers, models with several types, the cache, the limit on calls, input validation and the error codes.

## Frontend

### Vehicle types are drawings on a road

NHTSA's type names are hard to picture. An "Incomplete Vehicle" is a cab on a bare frame, and a "Multipurpose Passenger Vehicle" is usually an SUV. So every type has its own drawing and colour, and its name next to it. The types a make builds stand on a road, each with its number of models, and a click on one shows only those models. The examples on the start page use the same road, so it is one component.

An earlier version showed every model as a licence plate. I liked the idea, but I wanted a more modern page. I kept what worked: a colour for each type, one big field for the make and the year, and movement between the views.

### Movement shows what changed

When the filter changes, the models that stay glide to their new place. The browser does that itself through its View Transitions API, and Angular's router starts it for every change of the URL. When the year changes, only the digits that differ roll, and the last models stay on the screen until the new ones arrive, so the page never flashes empty. People who turn off animations on their device see none.

### Standard controls where they are good enough

The list of makes is Angular Material's autocomplete, because keyboard and screen reader support is hard to get right there. The year is a normal `<select>`, which already works with a keyboard and on a phone. Browsers that can style its open list show the years like a calendar.

### The URL holds the selection

The make, the year and the type are in the address, for example `/?make=460&year=2015&type=3`. So a view can be shared, bookmarked and reloaded, and the back button works. The page reads its state from there, so it does not need a state library.

### A new choice cancels the old request

Every request is an `httpResource`, which gives the page the data, the loading state and the error as signals. When the make or the year changes, it sends a new request and cancels the old one, so a slow answer for 2014 can never replace the answer for 2015. Filtering by type or name sends no request, because every model already has its types.

### Finding one of 12,000 makes

The browser has the whole list and searches it on every key. In alphabetical order, "toy" would show TOY CARRIERS, INC above TOYOTA, and NHTSA does not say which makes are well known. So 43 of them are in a short list in the code, and they come first.

### Tests

The 24 tests use sample answers instead of the API. Some open a URL, click and type like a user, and check what is on the screen. The others cover the make search, the error messages and the parts of the page, such as a drawing for every vehicle type.

## Docker and CI

### Two containers behind one address

One container runs the API. The other runs nginx, which serves the built Angular files and passes every call to `/api` on to the API. The browser only talks to one address, so no CORS rules are needed, and the API cannot be reached from outside. Each part can be rebuilt and restarted alone.

### Small images that do not run as root

Both images are built in two stages. The first one has the full .NET SDK or Node. The second one keeps only the finished app and what it needs to run. Both containers run as a normal user, so someone who breaks into one has few rights.

### Every push is checked on a clean machine

GitHub Actions builds both parts, runs all tests and checks the formatting. Then it starts the containers and asks for the page and the API through nginx. This runs on Linux, so it also finds mistakes that Windows hides, such as wrong capitals in a file name.

## Hosting

### One small server behind CloudFront

The app runs on AWS, on one EC2 server (`t3.small`) with the same `compose.yaml` that I use on my PC. CloudFront stands in front of it and gives the app an HTTPS address without buying a domain. The account is on AWS's free plan, so the app only uses free credits, about $20 a month.

More would cost more without helping a small app. A load balancer alone costs more than this server, and a second server would have its own cache and its own limit on calls to NHTSA. App Runner would have been simpler, but AWS has closed it to new customers.

### Only CloudFront can reach the server

The firewall lets in only CloudFront's own servers, and only on the port of the app. AWS keeps the list of those servers up to date. There is no open SSH port and no key file. I open a terminal through AWS Session Manager, which uses my AWS login.

### CloudFront does not cache

It passes every request on to the server. The API already keeps NHTSA's answers in memory, and browsers keep the scripts and the font for a year. So another cache would add little, and a new version is live as soon as the containers have restarted.

CloudFront waits 60 seconds for an answer instead of the usual 30. In the worst case, when many calls are waiting and NHTSA is slow, the API needs up to 48 seconds before it gives up. This way the user still sees our error message and not CloudFront's.

## Assumptions

- Model years run from 1981 to next year. NHTSA has no models before 1981, and next year's models are already on sale.
- Every make in NHTSA's list is offered, including trailer and motorcycle makers, because the task uses the full list.
- A make without models in a year is not an error, so the answer is an empty list.
- Names are shown the way NHTSA writes them. Rows without a name are skipped.
- Most people look for the current year, so the page starts with it.
- Users have a recent browser. The page uses CSS that all major browsers have supported since 2024. A few newer extras, such as the gliding tiles, are simply missing in older ones.

## Trade-offs

| Choice                                           | What I get                                                     | What it costs                                                                                                                    |
| ------------------------------------------------ | -------------------------------------------------------------- | -------------------------------------------------------------------------------------------------------------------------------- |
| A type for every model                           | Models can be filtered and counted by type                     | More calls the first time: one year of Ford takes 6 (its types, then 5 lists). After that it takes none for 24 hours.            |
| If one type fails, the request fails             | A list is never missing models without a warning               | The user has to try again. That is quick, because the types that did load are already in memory.                                 |
| Cache in memory                                  | Nothing extra to install or pay for                            | It is empty after a restart, and two servers would not share it.                                                                 |
| One limit for all calls to NHTSA                 | One busy user cannot get the server blocked for everyone       | After a burst, the next user waits a few seconds. If ten people look up new makes at the same moment, some of them get an error. |
| All makes in one list, no search route           | The browser can search on every key without calling the server | About 490 KB, or 125 KB compressed, when the page opens.                                                                         |
| Nine drawings made for this page                 | A type is clear at a glance, and there are no pictures to load | If NHTSA adds a type, it only has a name until someone draws it.                                                                 |
| Two containers instead of one                    | nginx serves files well, and each part can be updated alone    | Two images to build, and nginx has to know where the API is.                                                                     |
| One server that I update by hand                 | Cheap, and the same setup as on my PC                          | The app is offline for a moment during an update, and nothing takes over if the server fails.                                    |
| Plain HTTP between CloudFront and the server     | No certificate to manage on the server                         | That part is not encrypted. The app has no logins and only public data, so nothing secret passes there.                          |
| Well-known makes are a list in the code          | TOYOTA comes before TOY CARRIERS, INC                          | A new brand has to be added by hand.                                                                                             |
| The frontend has its own copy of the API's types | No code generator for three small types                        | When the API changes, `vehicle-api.ts` has to change too.                                                                        |

## Next steps

- Share the cache through Redis if the app ever runs on more than one server. `HybridCache` supports that without changes to `CachedVehicleCatalog`.
- Load the list of makes when the API starts, so the first user does not wait for it.
- Give every user a fair share of the calls to NHTSA. The limit is for the whole server, so one busy user can make the others wait.
- Deploy from GitHub Actions. Now I open a terminal on the server, pull the code and build it there.
- Test both parts together in a real browser. Each part is tested alone now, so the tests would not notice if the API and the frontend stopped fitting together.
- Run a daily test against the real NHTSA API. The current tests use sample answers, so they would not notice if NHTSA changed its format.

## How I used AI

I used Claude Code to plan the work, to write most of the code and tests, and to review it. I chose the stack and questioned what it made. My question about the structure of the backend led to the three projects, and I had the page redesigned twice. I read all the code, changed what I did not like, and ran the tests before committing.

**One thing it got wrong: the cache.** The version in the first backend commit stores every answer, and all its tests pass, but they only send one request after another. When ten users ask for the same list at the same moment, before it is stored, each of them calls NHTSA. Once every model also showed its types, that meant 60 calls for Ford 2015 instead of 6. I replaced that cache with `HybridCache` and added a test that fails on the old one (`Shares_one_call_between_requests_that_arrive_together`).
