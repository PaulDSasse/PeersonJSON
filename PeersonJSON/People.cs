using System.Text.Json;
using System.Text.Json.Serialization;

namespace PersonJSONCore
{
    public class People
    {
        //
        private readonly HashSet<Person> _personList = [];
        public List<Person> GetAll()
        {
            return _personList.ToList();
        }

        public string GetEmailList(PersonType PersonType) { 
            var ret = string.Empty;
            var emails = _personList
                .Where(p => p.PersonType == PersonType)
                .Select(p => p.Email)
                .Where(email => !string.IsNullOrEmpty(email))
                .ToList();
            ret = string.Join(";", emails);
            return ret;
        }

        public EditResult Update(Person oldPerson, Person newPerson)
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


        public bool Add(Person NewPerson)
        {
            return _personList.Add(NewPerson);
        }

        public bool Remove(Person PersonToRemove)
        {
            return _personList.Remove(PersonToRemove);
        }

        public void Reset()
        {
            _personList.Clear();
        }

        public string Serialize()
        {
            return JsonSerializer.Serialize(
                _personList,
                JsonOptions);
        }

        public void LoadFromJson(string json)
        {
            var people = JsonSerializer.Deserialize<List<Person>>(json, JsonOptions);

            HashSet<Person> tempPersonList = [];

            if (people is not null)
            {
                foreach (var person in people)
                {
                    tempPersonList.Add(person);
                }
            }

            if (tempPersonList.Count > 0)
            {
                _personList.Clear();

                foreach (var person in tempPersonList)
                {
                    _personList.Add(person);
                }
            }
        }

        private static readonly JsonSerializerOptions JsonOptions = new()
        {
            WriteIndented = true,
            Converters =
            {
                    new JsonStringEnumConverter()
            }
        };
    }
}