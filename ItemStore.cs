
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using CampusLostAndFound;

namespace CampusLostAndFoundLogandRecoveryTips
{
    public class LostFoundItem
    {
        public int Id { get; set; }

        public string ItemName { get; set; }
        public string Type { get; set; }
        public string Location { get; set; }
        public DateTime ReportDate { get; set; }
        public string Status { get; set; }
        public string Description { get; set; }
        public string ContactEmail { get; set; }
        public string PickupLocation { get; set; }
    }

    public static class ItemStore
    {
        public static void Add(LostFoundItem item)
        {
            if (item == null)
                throw new ArgumentNullException(nameof(item));

            using (SqlConnection connection = DatabaseConnection.GetConnection())
            {
                connection.Open();

                int reportTypeId = GetLookupId(
                    connection,
                    "dbo.ReportTypes",
                    "ReportTypeID",
                    "TypeName",
                    item.Type);

                int statusId = GetLookupId(
                    connection,
                    "dbo.ItemStatuses",
                    "StatusID",
                    "StatusName",
                    item.Status);

                string query = @"
                    INSERT INTO dbo.ItemReports
                    (
                        ItemName,
                        ReportTypeID,
                        Location,
                        ReportDate,
                        StatusID,
                        Description,
                        ContactEmail,
                        PickupLocation
                    )
                    VALUES
                    (
                        @ItemName,
                        @ReportTypeID,
                        @Location,
                        @ReportDate,
                        @StatusID,
                        @Description,
                        @ContactEmail,
                        @PickupLocation
                    );";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.Add("@ItemName", SqlDbType.NVarChar, 150)
                        .Value = (object)item.ItemName ?? DBNull.Value;

                    command.Parameters.Add("@ReportTypeID", SqlDbType.Int)
                        .Value = reportTypeId;

                    command.Parameters.Add("@Location", SqlDbType.NVarChar, 200)
                        .Value = (object)item.Location ?? DBNull.Value;

                    command.Parameters.Add("@ReportDate", SqlDbType.DateTime)
                        .Value = item.ReportDate;

                    command.Parameters.Add("@StatusID", SqlDbType.Int)
                        .Value = statusId;

                    command.Parameters.Add("@Description", SqlDbType.NVarChar, -1)
                        .Value = (object)item.Description ?? DBNull.Value;

                    command.Parameters.Add("@ContactEmail", SqlDbType.NVarChar, 150)
                        .Value = (object)item.ContactEmail ?? DBNull.Value;

                    command.Parameters.Add("@PickupLocation", SqlDbType.NVarChar, 200)
                        .Value = (object)item.PickupLocation ?? DBNull.Value;

                    command.ExecuteNonQuery();
                }
            }
        }

        public static List<LostFoundItem> GetAll()
        {
            List<LostFoundItem> items = new List<LostFoundItem>();

            string query = @"
                SELECT
                    ir.ItemID,
                    ir.ItemName,
                    rt.TypeName AS ReportType,
                    ir.Location,
                    ir.ReportDate,
                    st.StatusName AS ItemStatus,
                    ir.Description,
                    ir.ContactEmail,
                    ir.PickupLocation
                FROM dbo.ItemReports ir
                INNER JOIN dbo.ReportTypes rt
                    ON ir.ReportTypeID = rt.ReportTypeID
                INNER JOIN dbo.ItemStatuses st
                    ON ir.StatusID = st.StatusID
                ORDER BY ir.CreatedAt DESC, ir.ItemID DESC;";

            using (SqlConnection connection = DatabaseConnection.GetConnection())
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                connection.Open();

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        LostFoundItem item = new LostFoundItem
                        {
                            Id = Convert.ToInt32(reader["ItemID"]),
                            ItemName = reader["ItemName"].ToString(),
                            Type = reader["ReportType"].ToString(),
                            Location = reader["Location"].ToString(),
                            ReportDate = Convert.ToDateTime(reader["ReportDate"]),
                            Status = reader["ItemStatus"].ToString(),
                            Description = reader["Description"] == DBNull.Value
                                ? string.Empty
                                : reader["Description"].ToString(),
                            ContactEmail = reader["ContactEmail"] == DBNull.Value
                                ? string.Empty
                                : reader["ContactEmail"].ToString(),
                            PickupLocation = reader["PickupLocation"] == DBNull.Value
                                ? string.Empty
                                : reader["PickupLocation"].ToString()
                        };

                        items.Add(item);
                    }
                }
            }

            return items;
        }

        private static int GetLookupId(
            SqlConnection connection,
            string tableName,
            string idColumn,
            string nameColumn,
            string value)
        {
            string query = "SELECT " + idColumn +
                           " FROM " + tableName +
                           " WHERE " + nameColumn + " = @Value;";

            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.Parameters.Add("@Value", SqlDbType.NVarChar, 50)
                    .Value = (object)value ?? DBNull.Value;

                object result = command.ExecuteScalar();

                if (result == null || result == DBNull.Value)
                {
                    throw new InvalidOperationException(
                        "The value '" + value + "' was not found in " + tableName + ".");
                }

                return Convert.ToInt32(result);
            }
        }
    }
}

