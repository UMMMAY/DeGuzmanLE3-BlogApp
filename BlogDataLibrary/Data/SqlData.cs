using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BlogDataLibrary.Database;
using BlogDataLibrary.Models;

namespace BlogDataLibrary.Data
{
    public class SqlData(ISqlDataAccess db)
    {
        private readonly ISqlDataAccess _db = db;
        
        private readonly string _connectionStringName = "Default"; //

        
        public User? Authenticate(string username, string password)
        {
            var results = _db.LoadData<User, dynamic>(
                "dbo.spUsers_Authenticate",
                new { Username = username, Password = password },
                _connectionStringName);

            return results.FirstOrDefault();
        }

       
        public void Register(string username, string password, string firstName, string lastName)
        {
            _db.SaveData(
                "dbo.spUsers_Register",
                new { Username = username, Password = password, FirstName = firstName, LastName = lastName },
                _connectionStringName);
        }

       
        public void AddPost(string title, string body, int authorId)
        {
            _db.SaveData(
                "dbo.spPosts_Insert",
                new { Title = title, Body = body, AuthorId = authorId },
                _connectionStringName);
        }

        
        public IEnumerable<PostListModel> ListPosts()
        {
            return _db.LoadData<PostListModel, dynamic>(
                "dbo.spPosts_List",
                new { },
                _connectionStringName);
        }

     
        public PostDetailModel? ShowPostDetails(int postId)
        {
            var results = _db.LoadData<PostDetailModel, dynamic>(
                "dbo.spPosts_Detail",
                new { PostId = postId },
                _connectionStringName);

            return results.FirstOrDefault();
        }
    }
}
