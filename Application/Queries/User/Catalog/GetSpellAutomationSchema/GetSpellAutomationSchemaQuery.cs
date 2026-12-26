using System.Text.Json;
using Application.Core.Mediatr.Requests.UserRequest;

namespace Application.Queries.User.Catalog.GetSpellAutomationSchema;

public class GetSpellAutomationSchemaQuery : UserRequest<JsonElement?>;
