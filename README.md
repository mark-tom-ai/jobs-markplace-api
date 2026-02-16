# Jobs Marketplace API

In-memory ASP.NET Core Web API for outsourcing jobs to subcontractors.

## Tech Stack
- .NET 8 Web API
- In-memory persistence with repository abstractions
- FluentValidation for request validation
- IMemoryCache for hot account searches/lookups
- xUnit + FluentAssertions + WebApplicationFactory for tests

## Run
```bash
dotnet restore
dotnet build
dotnet run
```

API starts from `Properties/launchSettings.json` profiles:
- `http://localhost:5200`
- `https://localhost:7070`

Swagger in development:
- `/swagger`

## Test
```bash
dotnet test
```

## Required Headers (mutating endpoints)
- `X-Actor-Type: Customer|Contractor`
- `X-Actor-Id: <int>`

## Seed Data
- Customers:
  - `1 John Smith`
  - `2 Ava Smiley`
  - `3 Liam Johnson`
- Contractors:
  - `101 Rapid Plumbing Co`
  - `102 BlueSky Electrical`
  - `103 Prime Roofing LLC`
- Seed job:
  - `aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa` (open, customer 1)
- Seed offer:
  - `bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb` (contractor 101, pending)

## API Summary
- Customer search:
  - `GET /api/customers/all?page=1&pageSize=25`
  - `GET /api/customers/{term}?page=1&pageSize=25`
  - `GET /api/customers?query={term}&page=1&pageSize=25`
- Contractor search:
  - `GET /api/contractors/all?page=1&pageSize=25`
  - `GET /api/contractors/{term}?page=1&pageSize=25`
  - `GET /api/contractors?query={term}&page=1&pageSize=25`
- Jobs:
  - `POST /api/jobs`
  - `GET /api/jobs/{id}`
  - `GET /api/jobs?page=1&pageSize=25&customerId=&status=`
  - `PUT /api/jobs/{id}`
  - `DELETE /api/jobs/{id}`
- Offers:
  - `POST /api/jobs/{jobId}/offers`
  - `GET /api/jobs/{jobId}/offers?page=1&pageSize=25`
  - `GET /api/offers/{id}`
  - `PUT /api/offers/{id}`
  - `DELETE /api/offers/{id}`
  - `POST /api/jobs/{jobId}/offers/{offerId}/accept`

## Design Notes
- 2-tier layering:
  - HTTP/API layer (Controllers + middleware)
  - Persistence layer (repository abstractions + in-memory implementations)
- Search optimization:
  - ID exact lookup for numeric terms
  - case-insensitive trigram candidate narrowing for partial text search
- Scalability:
  - paginated list/search endpoints
  - concurrent dictionaries + relation indexes (`JobId->Offers`, `CustomerId->Jobs`)
  - memory cache for customer/contractor by-id + search responses

## Future SQL Server Migration
- Keep API/service contracts unchanged.
- Replace in-memory repositories with EF Core SQL Server repositories implementing the same interfaces:
  - `ICustomerRepository`
  - `IContractorRepository`
  - `IJobRepository`
  - `IJobOfferRepository`
