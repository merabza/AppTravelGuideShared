# AppTravelGuideShared

`AppTravelGuideShared.Contracts`: API route constants and the typed API client of the TravelGuide web app's backend
(AppTravelGuide, travelguide.merab.pvt.ge). Built like AppErrataGeShared (merabza/TravelGuide#2).

## Repository layout

Cloned into the workspace `D:\1WorkDotnet\AppTravelGuide`, next to the backend repository `AppTravelGuide/`.

| Project | Content |
|---|---|
| `AppTravelGuideShared.Contracts` | routes (`ApiRoutes`), API client (`AppTravelGuideApiClient`: the current user and login so far) |
| `AppTravelGuideShared.Contracts.Tests` | xUnit tests |

Solution: `AppTravelGuideShared.slnx`. The library becomes a BaGetter package once SupportTools registers it (project
`AppTravelGuideShared`, package workspace `D:\1WorkPackages\AppTravelGuideShared`); until then AppTravelGuide refers
to this clone with a ProjectReference, which SupportTools' "Distribute all packages" switches to the package.

## Build

```powershell
dotnet build AppTravelGuideShared.slnx
```

```powershell
dotnet test AppTravelGuideShared.slnx
```

Issues live in [merabza/TravelGuide](https://github.com/merabza/TravelGuide/issues) (#2: the web version).
