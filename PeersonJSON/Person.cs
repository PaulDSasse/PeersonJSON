using System.Text.Json;
using System.Text.Json.Serialization;

namespace PeersonJSON
{
 
    public enum EditResult
    {
        Success,
        FailedToRemove,
        FailedToAdd,
        UnknownError,
    }

    public enum PersonType
    {
        Client,
        ReferredBy,
        ITPartner,
        CCPartner,
        Other,
    }
    
    public static class People
    {

        public static List<Person> GetAll()
        {
            return PersonList.ToList();
        }
        static People()
        {
            PersonList = new HashSet<Person>();
        }

        static HashSet<Person> PersonList;

        public static EditResult Update(Person oldPerson, Person newPerson)
        {
            EditResult ret = EditResult.UnknownError;

            var removed = Remove(oldPerson);

            if (!removed)
            {
                ret = EditResult.FailedToRemove;
            }
            else
            {
                var added = Add(newPerson);

                if (!added)
                {
                    // rollback to prevent data loss
                    Add(oldPerson);
                    ret = EditResult.FailedToAdd;
                }
                else
                {
                    ret = EditResult.Success;
                }
            }

            return ret;
        }


        public static bool Add(Person NewPerson)
        {
            return PersonList.Add(NewPerson);
        }

        public static bool Remove(Person PersonToRemove)
        {
            return PersonList.Remove(PersonToRemove);
        }

        public static bool Reset()
        {
            PersonList.Clear();
            return true;
        }

        public static string Serialize()
        {
            return JsonSerializer.Serialize(
                PersonList,
                new JsonSerializerOptions
                {
                    WriteIndented = true,
                    Converters = { new JsonStringEnumConverter() },
                });
        }

    }
    public record Person
    {
        public required string? firstName { get; init; }
        public required string? lastName { get; init; }
        public required PersonType? PersonType { get; init; }
        public required string? Email { get; init; }
    }
}