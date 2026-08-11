using System.Data.SqlClient;
using UserManagementApiMvc.Models;

namespace UserManagementApiMvc.DataAccess
{
    public class UserRepository
    {
        private readonly string _connectionString;

        public UserRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection");
        }

        public bool IsUsernameExists(string username)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand("SELECT COUNT(1) FROM Users WHERE Username = @Username", conn);
                cmd.Parameters.AddWithValue("@Username", username);
                return (int)cmd.ExecuteScalar() > 0;
            }
        }

        public void RegisterUser(string name, string username, string passwordHash, string language, string mobileNumber, string verificationToken)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand(
                    "INSERT INTO Users (Name, Username, PasswordHash, Language, MobileNumber, VerificationToken, Role) VALUES (@Name, @Username, @PasswordHash, @Language, @MobileNumber, @VerificationToken, 'User')",
                    conn);
                cmd.Parameters.AddWithValue("@Name", name);
                cmd.Parameters.AddWithValue("@Username", username);
                cmd.Parameters.AddWithValue("@PasswordHash", passwordHash);
                cmd.Parameters.AddWithValue("@Language", language);
                cmd.Parameters.AddWithValue("@MobileNumber", (object)mobileNumber ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@VerificationToken", verificationToken);
                cmd.ExecuteNonQuery();
            }
        }

        public bool VerifyEmail(string token)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand(
                    "UPDATE Users SET IsVerified = 1, VerificationToken = NULL WHERE VerificationToken = @Token AND IsVerified = 0",
                    conn);
                cmd.Parameters.AddWithValue("@Token", token);
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public (bool Success, string Role, int UserId, string Message) ValidateLogin(string username, string password)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand(
                    "SELECT Id, PasswordHash, IsVerified, IsEnabled, Role FROM Users WHERE Username = @Username",
                    conn);
                cmd.Parameters.AddWithValue("@Username", username);

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    if (!reader.Read())
                        return (false, null, 0, "Invalid Username/Password");

                    string storedHash = reader.GetString(1);
                    bool isVerified = reader.GetBoolean(2);
                    bool isEnabled = reader.GetBoolean(3);
                    string role = reader.GetString(4);
                    int userId = reader.GetInt32(0);

                    if (!BCrypt.Net.BCrypt.Verify(password, storedHash))
                        return (false, null, 0, "Invalid Username/Password");

                    if (!isVerified)
                        return (false, null, 0, "Account not Verified");

                    if (!isEnabled)
                        return (false, null, 0, "Account Disabled");

                    return (true, role, userId, "Success");
                }
            }
        }

        public UserDetailsViewModel GetUserDetails(int userId)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand(
                    "SELECT Name, Username, Language, MobileNumber FROM Users WHERE Id = @Id",
                    conn);
                cmd.Parameters.AddWithValue("@Id", userId);

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        string language = reader.GetString(2);
                        var model = new UserDetailsViewModel
                        {
                            Name = reader.GetString(0),
                            Username = reader.GetString(1),
                            Language = language,
                            MobileNumber = reader.IsDBNull(3) ? "" : reader.GetString(3)
                        };

                        if (language == "DE")
                        {
                            model.LabelName = "Name:";
                            model.LabelUsername = "Nutzername:";
                            model.LabelLanguage = "Sprache:";
                            model.LabelMobileNumber = "Handynummer:";
                        }
                        else
                        {
                            model.LabelName = "Name:";
                            model.LabelUsername = "Username:";
                            model.LabelLanguage = "Language:";
                            model.LabelMobileNumber = "Mobile Number:";
                        }

                        return model;
                    }
                }
            }
            return null;
        }

        public List<AdminUserViewModel> GetAllUsers()
        {
            List<AdminUserViewModel> users = new List<AdminUserViewModel>();
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand(
                    "SELECT Id, Name, Username, CreatedDate, IsEnabled FROM Users WHERE Role = 'User' ORDER BY Id DESC",
                    conn);

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    int serial = 0;
                    while (reader.Read())
                    {
                        serial++;
                        users.Add(new AdminUserViewModel
                        {
                            Id = reader.GetInt32(0),
                            SerialNumber = serial,
                            Name = reader.GetString(1),
                            Email = reader.GetString(2),
                            CreatedDate = reader.GetDateTime(3),
                            IsEnabled = reader.GetBoolean(4)
                        });
                    }
                }
            }
            return users;
        }

        public void ToggleUserStatus(int userId, bool isEnabled)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand(
                    "UPDATE Users SET IsEnabled = @IsEnabled WHERE Id = @Id AND Role = 'User'",
                    conn);
                cmd.Parameters.AddWithValue("@IsEnabled", isEnabled);
                cmd.Parameters.AddWithValue("@Id", userId);
                cmd.ExecuteNonQuery();
            }
        }

        public ApiResponseModel GetUserByUsername(string username)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand(
                    "SELECT Name, Username, Language, MobileNumber FROM Users WHERE Username = @Username AND Role = 'User'",
                    conn);
                cmd.Parameters.AddWithValue("@Username", username);

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        return new ApiResponseModel
                        {
                            Name = reader.GetString(0),
                            Username = reader.GetString(1),
                            Language = reader.GetString(2),
                            MobileNumber = reader.IsDBNull(3) ? "" : reader.GetString(3)
                        };
                    }
                }
            }
            return null;
        }
    }
}
