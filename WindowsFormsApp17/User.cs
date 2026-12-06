using Newtonsoft.Json;
using System;
using System.Collections.Generic;

namespace WindowsFormsApp17
{
    public class User
    {
        [JsonProperty] private string name;
        [JsonProperty] private string email;
        [JsonProperty] private string password;
        [JsonProperty] List<Post> posts;

        [JsonConstructor]
        private User() { }

        public User(string name, string email, string password)
        {
            this.name = name;
            this.email = email;
            this.password = password;
            posts = new List<Post>();
        }

        public string GetName() => name;
        public string GetEmail() => email;
        public List<Post> GetPosts() => posts;

        public void AddPost(Post post)
        {
            posts.Add(post);
        }
    }
}
