namespace AppTravelGuideShared.Contracts.V1.Routes;

//TravelGuide-ის ვებ-აპის API-ის მისამართები: api/v1 + ჯგუფის საფუძველი + მარშრუტი. თითო ჯგუფი ერთი ცხრილის
//უფლებებს ამოწმებს (TableRightsFilter): GET-ს ნახვის, POST-ს შექმნის უფლება სჭირდება
public static class ApiRoutes
{
    private const string Api = "api";
    private const string Version = "v1";
    public const string ApiBase = Api + "/" + Version;

    //მდებარეობიანი საწყისი წერტილები (FromPoints)
    public static class StartPointsRoute
    {
        public const string StartPointsBase = "/startpoints";

        // GET api/v1/startpoints
        public const string GetStartPoints = "";
    }

    //გზის დროის ინტერვალები (MinDistanceTimes)
    public static class RoadTimeIntervalsRoute
    {
        public const string RoadTimeIntervalsBase = "/roadtimeintervals";

        // GET api/v1/roadtimeintervals
        public const string GetRoadTimeIntervals = "";
    }

    //საწყისი წერტილიდან ინტერვალში მოხვედრილი ადგილები (Places)
    public static class RecommendedPlacesRoute
    {
        public const string RecommendedPlacesBase = "/recommendedplaces";

        // GET api/v1/recommendedplaces?fromPointId=1&minRoadTimeMinutes=30&maxVisitsCount=0&skip=0&take=20
        public const string GetRecommendedPlaces = "";
    }

    //მოტოციკლები (Motorcycles)
    public static class MotorcyclesRoute
    {
        public const string MotorcyclesBase = "/motorcycles";

        // GET api/v1/motorcycles
        public const string GetMotorcycles = "";
    }

    //ვიზიტები (Visits)
    public static class VisitsRoute
    {
        public const string VisitsBase = "/visits";

        // GET api/v1/visits/bylocation/{locationId:int}
        public const string GetLocationVisits = "/bylocation/{locationId:int}";

        // POST api/v1/visits
        public const string PostVisit = "";
    }

    //ვიზიტის სურათები (VisitImages)
    public static class VisitImagesRoute
    {
        public const string VisitImagesBase = "/visits/{visitId:int}/images";

        // POST api/v1/visits/{visitId:int}/images — multipart/form-data, ფაილის ველი file
        public const string PostVisitImage = "";

        // GET api/v1/visits/{visitId:int}/images/{visitImageId:int} — სურათის ფაილი
        public const string GetVisitImage = "/{visitImageId:int}";
    }
}
