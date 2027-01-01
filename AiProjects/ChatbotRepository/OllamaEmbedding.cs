using System;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Web.Script.Serialization;

namespace AiProjects
{
    public class OllamaEmbedding
    {
        private readonly HttpClient _client;

        private const string Url =
              "http://127.0.0.1:11434/api/embeddings";

        //Taghire Port Ollama => Wun + R => sysdm.cpl => Advanced => Environment Variable 
        //=> User variables for 494250 => New => Variable name = OLLAMA_HOST , Variable value = 127.0.0.1:11434

        private const string Model = "bge-m3:latest";

        /// <summary>Embedding model name (part of the index signature: changing it invalidates stored vectors).</summary>
        public static string ModelName { get { return Model; } }
        //"nomic-embed:latest";


        public OllamaEmbedding()
        {
            _client =
                new HttpClient();

            _client.Timeout =
                TimeSpan.FromMinutes(10);
        }


        public async Task<float[]> CreateEmbeddingAsync(
            string text)
        {
            JavaScriptSerializer serializer =
                new JavaScriptSerializer();


            EmbeddingRequest request =
                new EmbeddingRequest
                {
                    model = Model,
                    prompt = text
                };


            string json =
                serializer.Serialize(
                    request);


            using (
                StringContent content =
                    new StringContent(
                        json,
                        Encoding.UTF8,
                        "application/json"))
            {
                HttpResponseMessage response =
                    await _client.PostAsync(
                        Url,
                        content);


                string responseJson =
                    await response.Content
                        .ReadAsStringAsync();


                if (!response.IsSuccessStatusCode)
                {
                    throw new Exception(
                        response.StatusCode +
                        "\r\n" +
                        responseJson);
                }


                EmbeddingResponse result =
                    serializer.Deserialize<
                        EmbeddingResponse>(
                            responseJson);


                if (
                    result == null ||
                    result.embedding == null)
                {
                    throw new Exception(
                        "Embedding دریافت نشد.");
                }


                return result.embedding;
            }
        }
    }


    public class EmbeddingRequest
    {
        public string model { get; set; }

        public string prompt { get; set; }
    }


    public class EmbeddingResponse
    {
        public float[] embedding { get; set; }
    }
}