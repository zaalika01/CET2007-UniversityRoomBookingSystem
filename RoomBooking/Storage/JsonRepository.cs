using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using RoomBooking.Exceptions;

namespace RoomBooking.Storage
{
    // Saves and loads a list of T (rooms or bookings) in a JSON file.
    public class JsonRepository<T> : IRepository<T>
    {
        private readonly string filePath;

        public JsonRepository(string filePath)
        {
            this.filePath = filePath;
        }

        public List<T> LoadAll()
        {
            string fileName = Path.GetFileName(filePath);

            if (!File.Exists(filePath))
            {
                throw new BookingException("The file '" + fileName + "' was not found.");
            }

            try
            {
                string json = File.ReadAllText(filePath);

                if (string.IsNullOrWhiteSpace(json))
                {
                    throw new BookingException("The file '" + fileName + "' is empty.");
                }

                // out-of-order is allowed so the "type" field of a room does not have to be first
                JsonSerializerOptions options = new JsonSerializerOptions { AllowOutOfOrderMetadataProperties = true };
                List<T> items = JsonSerializer.Deserialize<List<T>>(json, options);

                if (items == null)
                {
                    throw new BookingException("The file '" + fileName + "' has no data.");
                }
                return items;
            }
            catch (JsonException ex)
            {
                // the text is not correct JSON (malformed data)
                throw new BookingException("The file '" + fileName + "' is malformed: " + ex.Message, ex);
            }
            catch (NotSupportedException ex)
            {
                // for example a room without a known "type"
                throw new BookingException("The file '" + fileName + "' has a record that cannot be read: " + ex.Message, ex);
            }
            catch (IOException ex)
            {
                throw new BookingException("The file '" + fileName + "' could not be read: " + ex.Message, ex);
            }
            catch (UnauthorizedAccessException ex)
            {
                throw new BookingException("No permission to read the file '" + fileName + "'.", ex);
            }
        }

        public void SaveAll(List<T> items)
        {
            string fileName = Path.GetFileName(filePath);

            try
            {
                JsonSerializerOptions options = new JsonSerializerOptions { WriteIndented = true };
                string json = JsonSerializer.Serialize(items, options);
                File.WriteAllText(filePath, json);
            }
            catch (IOException ex)
            {
                throw new BookingException("The file '" + fileName + "' could not be saved: " + ex.Message, ex);
            }
            catch (UnauthorizedAccessException ex)
            {
                throw new BookingException("No permission to write the file '" + fileName + "'.", ex);
            }
        }
    }
}
