using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WindowsFormsApp17
{
    public class Post
    {
        [JsonProperty] private string title;
        [JsonProperty] private string content;

        [JsonConstructor]
        private Post() { }

        public Post(string title, string content)
        {
            this.title = title;
            this.content = content;
        }

        public string GetTitle() => title;
    }
}
