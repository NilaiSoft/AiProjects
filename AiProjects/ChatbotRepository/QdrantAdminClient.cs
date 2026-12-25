using System;
using System.Collections.Generic;
using System.Globalization;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Web.Script.Serialization;

namespace AiProjects
{
    public sealed class QdrantCollectionInfo
    {
        public string Name { get; set; }

        /// <summary>-1 = unknown.</summary>
        public long PointsCount { get; set; }

        public string Status { get; set; }

        public int VectorSize { get; set; }

        public string Distance { get; set; }

        public QdrantCollectionInfo()
        {
            Name = string.Empty;
            PointsCount = -1;
            Status = string.Empty;
            Distance = string.Empty;
        }

        public override string ToString()
        {
            return Name;
        }
    }

    public sealed class QdrantPointInfo
    {
        /// <summary>The id exactly as Qdrant gave it (a number or a string).</summary>
        public object Id { get; set; }

        public Dictionary<string, object> Payload { get; set; }

        /// <summary>Only filled when the vector was requested.</summary>
        public float[] Vector { get; set; }

        public QdrantPointInfo()
        {
            Payload = new Dictionary<string, object>();
        }

        public string IdText
        {
            get { return Convert.ToString(Id, CultureInfo.InvariantCulture) ?? string.Empty; }
        }

        public string GetText(string key)
        {
            object value;

            if (Payload == null || !Payload.TryGetValue(key, out value) || value == null)
                return string.Empty;

            return Convert.ToString(value, CultureInfo.InvariantCulture) ?? string.Empty;
        }
    }

    public sealed class QdrantPage
    {
        public List<QdrantPointInfo> Points { get; private set; }

        /// <summary>Offset of the next page; null = this is the last page.</summary>
        public object NextOffset { get; set; }

        public QdrantPage()
        {
            Points = new List<QdrantPointInfo>();
        }
    }

    /// <summary>
    /// A small client for Qdrant's REST API, used by the data browser form:
    /// collections, paging through points, and edit / add / delete.
    /// It is separate from QdrantService, which is only for the RAG pipeline.
    /// </summary>
    public sealed class QdrantAdminClient : IDisposable
    {
        private readonly HttpClient _http;
        private readonly JavaScriptSerializer _json;

        public string BaseUrl { get; private set; }

        public QdrantAdminClient(string baseUrl)
        {
            BaseUrl = (baseUrl ?? string.Empty).Trim().TrimEnd('/');

            _http = new HttpClient
            {
                BaseAddress = new Uri(BaseUrl),
                Timeout = TimeSpan.FromSeconds(30)
            };

            _json = new JavaScriptSerializer { MaxJsonLength = int.MaxValue };
        }

        // ------------------------------------------------------------------
        // Server and collections
        // ------------------------------------------------------------------

        public async Task<string> GetServerVersionAsync()
        {
            Dictionary<string, object> root = await SendAsync(HttpMethod.Get, "/", null);

            return Text(root, "version");
        }

        public async Task<List<string>> ListCollectionNamesAsync()
        {
            Dictionary<string, object> root = await SendAsync(HttpMethod.Get, "/collections", null);

            var names = new List<string>();

            foreach (object item in Items(Dict(root, "result"), "collections"))
            {
                string name = Text(item as Dictionary<string, object>, "name");

                if (name.Length > 0) names.Add(name);
            }

            return names;
        }

        public async Task<QdrantCollectionInfo> GetCollectionAsync(string name)
        {
            Dictionary<string, object> root =
                await SendAsync(HttpMethod.Get, "/collections/" + Uri.EscapeDataString(name), null);

            Dictionary<string, object> result = Dict(root, "result");

            var info = new QdrantCollectionInfo
            {
                Name = name,
                Status = Text(result, "status")
            };

            object count;

            if (result != null && result.TryGetValue("points_count", out count) && count != null)
                info.PointsCount = Convert.ToInt64(count, CultureInfo.InvariantCulture);

            Dictionary<string, object> vectors =
                Dict(Dict(Dict(result, "config"), "params"), "vectors");

            if (vectors != null)
            {
                // One unnamed vector: { size, distance }. Named vectors: { name: { size, distance } }.
                if (!vectors.ContainsKey("size"))
                {
                    foreach (KeyValuePair<string, object> pair in vectors)
                    {
                        var inner = pair.Value as Dictionary<string, object>;

                        if (inner != null) { vectors = inner; break; }
                    }
                }

                object size;

                if (vectors.TryGetValue("size", out size) && size != null)
                    info.VectorSize = Convert.ToInt32(size, CultureInfo.InvariantCulture);

                info.Distance = Text(vectors, "distance");
            }

            return info;
        }

        // ------------------------------------------------------------------
        // Points
        // ------------------------------------------------------------------

        /// <summary>One page of points. searchText (optional) filters by content, file name or id.</summary>
        public async Task<QdrantPage> ScrollAsync(string collection, int limit, object offset, string searchText)
        {
            var body = new Dictionary<string, object>
            {
                { "limit", limit },
                { "with_payload", true },
                { "with_vector", false }
            };

            if (offset != null) body["offset"] = offset;

            if (!string.IsNullOrWhiteSpace(searchText))
                body["filter"] = BuildSearchFilter(searchText.Trim());

            Dictionary<string, object> root = await SendAsync(
                HttpMethod.Post, PointsUrl(collection) + "/scroll", body);

            Dictionary<string, object> result = Dict(root, "result");

            var page = new QdrantPage();

            foreach (object item in Items(result, "points"))
            {
                QdrantPointInfo point = ReadPoint(item as Dictionary<string, object>);

                if (point != null) page.Points.Add(point);
            }

            object next;

            if (result != null && result.TryGetValue("next_page_offset", out next))
                page.NextOffset = next;

            return page;
        }

        public async Task<QdrantPointInfo> GetPointAsync(string collection, object id, bool withVector)
        {
            var body = new Dictionary<string, object>
            {
                { "ids", new object[] { id } },
                { "with_payload", true },
                { "with_vector", withVector }
            };

            Dictionary<string, object> root = await SendAsync(HttpMethod.Post, PointsUrl(collection), body);

            foreach (object item in Items(root, "result"))
            {
                QdrantPointInfo point = ReadPoint(item as Dictionary<string, object>);

                if (point != null) return point;
            }

            throw new Exception("چانک پیدا نشد (ممکن است حذف شده باشد).");
        }

        /// <summary>Creates the point or replaces it completely (vector and payload).</summary>
        public async Task UpsertPointAsync(string collection, object id, float[] vector, Dictionary<string, object> payload)
        {
            var point = new Dictionary<string, object>
            {
                { "id", id },
                { "vector", vector },
                { "payload", payload }
            };

            await SendAsync(
                HttpMethod.Put,
                PointsUrl(collection) + "?wait=true",
                new Dictionary<string, object> { { "points", new object[] { point } } });
        }

        /// <summary>Replaces the whole payload of a point; its vector is not touched.</summary>
        public async Task OverwritePayloadAsync(string collection, object id, Dictionary<string, object> payload)
        {
            await SendAsync(
                HttpMethod.Put,
                PointsUrl(collection) + "/payload?wait=true",
                new Dictionary<string, object>
                {
                    { "payload", payload },
                    { "points", new object[] { id } }
                });
        }

        public async Task DeletePointsAsync(string collection, List<object> ids)
        {
            if (ids == null || ids.Count == 0) return;

            await SendAsync(
                HttpMethod.Post,
                PointsUrl(collection) + "/delete?wait=true",
                new Dictionary<string, object> { { "points", ids.ToArray() } });
        }

        // ------------------------------------------------------------------
        // Helpers
        // ------------------------------------------------------------------

        private static string PointsUrl(string collection)
        {
            return "/collections/" + Uri.EscapeDataString(collection) + "/points";
        }

        private static object BuildSearchFilter(string text)
        {
            var should = new List<object>();

            should.Add(new Dictionary<string, object>
            {
                { "key", "content" },
                { "match", new Dictionary<string, object> { { "text", text } } }
            });

            should.Add(new Dictionary<string, object>
            {
                { "key", "file_name" },
                { "match", new Dictionary<string, object> { { "text", text } } }
            });

            Guid guid;
            long number;

            if (Guid.TryParse(text, out guid))
            {
                should.Add(new Dictionary<string, object>
                {
                    { "has_id", new object[] { guid.ToString() } }
                });
            }
            else if (long.TryParse(text, NumberStyles.None, CultureInfo.InvariantCulture, out number))
            {
                should.Add(new Dictionary<string, object>
                {
                    { "has_id", new object[] { number } }
                });
            }

            return new Dictionary<string, object> { { "should", should } };
        }

        private static QdrantPointInfo ReadPoint(Dictionary<string, object> raw)
        {
            if (raw == null || !raw.ContainsKey("id")) return null;

            var point = new QdrantPointInfo { Id = raw["id"] };

            var payload = Dict(raw, "payload");

            if (payload != null) point.Payload = payload;

            object vector;

            if (raw.TryGetValue("vector", out vector) && vector != null)
            {
                var named = vector as Dictionary<string, object>;

                // Named vectors: take the first one.
                if (named != null)
                {
                    vector = null;

                    foreach (KeyValuePair<string, object> pair in named)
                    {
                        vector = pair.Value;
                        break;
                    }
                }

                var numbers = vector as object[];

                if (numbers != null)
                {
                    var values = new float[numbers.Length];

                    for (int i = 0; i < numbers.Length; i++)
                        values[i] = Convert.ToSingle(numbers[i], CultureInfo.InvariantCulture);

                    point.Vector = values;
                }
            }

            return point;
        }

        private async Task<Dictionary<string, object>> SendAsync(HttpMethod method, string url, object body)
        {
            using (var request = new HttpRequestMessage(method, url))
            {
                if (body != null)
                {
                    request.Content = new StringContent(
                        _json.Serialize(body), Encoding.UTF8, "application/json");
                }

                HttpResponseMessage response = await _http.SendAsync(request);

                string text = await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                {
                    throw new Exception(
                        "Qdrant: " + (int)response.StatusCode + " " + response.ReasonPhrase +
                        (string.IsNullOrWhiteSpace(text) ? string.Empty : "\r\n" + text));
                }

                return _json.DeserializeObject(text) as Dictionary<string, object>;
            }
        }

        private static Dictionary<string, object> Dict(Dictionary<string, object> data, string key)
        {
            object value;

            if (data == null || !data.TryGetValue(key, out value)) return null;

            return value as Dictionary<string, object>;
        }

        private static object[] Items(Dictionary<string, object> data, string key)
        {
            object value;

            if (data == null || !data.TryGetValue(key, out value)) return new object[0];

            return value as object[] ?? new object[0];
        }

        private static string Text(Dictionary<string, object> data, string key)
        {
            object value;

            if (data == null || !data.TryGetValue(key, out value) || value == null) return string.Empty;

            return Convert.ToString(value, CultureInfo.InvariantCulture) ?? string.Empty;
        }

        public void Dispose()
        {
            _http.Dispose();
        }
    }

    /// <summary>Small JSON text helpers for the viewer and the editor.</summary>
    public static class QdrantJson
    {
        /// <summary>Indents a compact JSON text (2 spaces).</summary>
        public static string Pretty(string json)
        {
            if (string.IsNullOrEmpty(json)) return string.Empty;

            var sb = new StringBuilder();
            int indent = 0;
            bool inString = false;

            for (int i = 0; i < json.Length; i++)
            {
                char c = json[i];

                if (inString)
                {
                    sb.Append(c);

                    if (c == '\\' && i + 1 < json.Length)
                        sb.Append(json[++i]);
                    else if (c == '"')
                        inString = false;

                    continue;
                }

                switch (c)
                {
                    case '"':
                        inString = true;
                        sb.Append(c);
                        break;

                    case '{':
                    case '[':
                        {
                            sb.Append(c);

                            int j = i + 1;

                            while (j < json.Length && char.IsWhiteSpace(json[j])) j++;

                            if (j < json.Length && (json[j] == '}' || json[j] == ']'))
                            {
                                sb.Append(json[j]); // empty object / array
                                i = j;
                            }
                            else
                            {
                                indent++;
                                sb.Append("\r\n").Append(new string(' ', indent * 2));
                            }

                            break;
                        }

                    case '}':
                    case ']':
                        indent = Math.Max(0, indent - 1);
                        sb.Append("\r\n").Append(new string(' ', indent * 2)).Append(c);
                        break;

                    case ',':
                        sb.Append(c).Append("\r\n").Append(new string(' ', indent * 2));
                        break;

                    case ':':
                        sb.Append(": ");
                        break;

                    default:
                        if (!char.IsWhiteSpace(c)) sb.Append(c);
                        break;
                }
            }

            return sb.ToString();
        }

        /// <summary>JavaScriptSerializer writes ' &lt; &gt; &amp; as \uXXXX; show them as normal characters.</summary>
        public static string Readable(string json)
        {
            return (json ?? string.Empty)
                .Replace("\\u0027", "'")
                .Replace("\\u003c", "<")
                .Replace("\\u003e", ">")
                .Replace("\\u0026", "&");
        }
    }
}
