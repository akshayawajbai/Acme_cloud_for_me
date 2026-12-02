# Performance tests

Empty on purpose. Load tests are planned once the first endpoints exist. Before writing one, agree with the owner on the workload (named and concurrent users, request mix, think time) and the response-time targets (p95 / p99 at the gateway per kind of call: lookups, paged lists, saves, sign-in, reports), and run against a production-sized database.
