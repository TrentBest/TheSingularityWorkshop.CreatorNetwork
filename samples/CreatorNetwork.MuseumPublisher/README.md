![The Singularity Workshop animated moniker](https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.Visualize/development/docs/assets/moniker.svg)

# Museum Publisher — independent CreatorNetwork publisher

This console application is a separate publisher process for the museum representation proof. It uploads two distinct assets to a running loopback Creator Node, receives finalized length/SHA-256 descriptors, then explicitly publishes a channel manifest referencing both assets.

## Run it

Start the development-only Node in one terminal:

```powershell
dotnet run -c Release --project .\src\CreatorNetwork.Node
```

In a second terminal, publish the museum fixture:

```powershell
dotnet run -c Release --project .\samples\CreatorNetwork.MuseumPublisher -- http://127.0.0.1:5080/
```

The sample creates `museum-gallery-demo`. Use a fresh Node data directory for a repeat run because asset IDs and the publication are create-only.

Then run the independent consumer:

```powershell
dotnet run -c Release --project .\samples\CreatorNetwork.MuseumConsumer -- http://127.0.0.1:5080/ museum-gallery-demo
```

The consumer retrieves the manifest and downloads only the approved alternative representation. It verifies the byte length and SHA-256 against the publication reference. It does not fetch the restricted original or follow its `SourceUri`.

## What this proves—and what it does not

- Publisher and consumer are separate processes using the host-neutral authoring client.
- Publication metadata and media bytes cross an actual HTTP boundary.
- The provider computes and returns finalized byte descriptors.
- The consumer verifies the selected representation after streaming it.
- The existing museum rights/provenance fixture remains illustrative; its trusted publisher/rights-holder allow-list is not production identity verification.
- This is one local loopback provider, not a two-provider migration proof or a production service.
- The Node has no authentication, private-audience enforcement, quotas, or production threat controls. Never expose it to a network.

---

<!-- THE SINGULARITY WORKSHOP FOOTER -->
<p align="center"><img src="https://raw.githubusercontent.com/TrentBest/FSM_API/master/Documentation/Branding/Avatar.jpg" alt="The Singularity Workshop avatar" width="180" /></p>
