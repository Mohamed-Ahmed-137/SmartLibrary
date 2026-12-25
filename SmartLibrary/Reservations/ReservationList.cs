using SmartLibrary.Common;
using SmartLibrary.Items;
using SmartLibrary.Members;
using System;
using System.Collections.Generic;
using System.Text;

namespace SmartLibrary.Reservations
{
    public class ReservationList
    {
        private List<Reservation> _reservations = new List<Reservation>();

        public int Count
        {
            get { return _reservations.Count; }
        }

        public Reservation Add(LibraryItem item, Member member, DateTime now)
        {
            for (int i = 0; i < _reservations.Count; i++)
            {
                Reservation r = _reservations[i];
                if (r.Item.Id == item.Id && r.Member.Id == member.Id)
                    throw new LibraryException("The member has already reserved the item");
            }

            Reservation created = new Reservation(item, member, now);
            _reservations.Add(created);
            return created;
        }

        public Reservation? NotifyNext(LibraryItem item, DateTime now, int holdDays)
        {
            for (int i = 0; i < _reservations.Count; i++)
            {
                Reservation r = _reservations[i];
                if (r.Item.Id == item.Id && !r.IsReady)
                {
                    r.MarkReady(now, holdDays);
                    return r;
                }
            }
            return null;
        }

        public int RemoveExpired(DateTime now)
        {
            int removed = 0;
            for (int i = _reservations.Count - 1; i >= 0; i--)
            {
                if (_reservations[i].IsExpired(now))
                {
                    _reservations.RemoveAt(i);
                    removed++;
                }
            }
            return removed;
        }

        public void Cancel(int reservationId)
        {
            for (int i = 0; i < _reservations.Count; i++)
            {
                if (_reservations[i].Id == reservationId)
                {
                    _reservations.RemoveAt(i);
                    return;
                }
            }
            throw new LibraryException("The reservation number does not exist");
        }

        public int CountWaiting(LibraryItem item)
        {
            int count = 0;
            for (int i = 0; i < _reservations.Count; i++)
            {
                if (_reservations[i].Item.Id == item.Id && !_reservations[i].IsReady)
                    count++;
            }
            return count;
        }

        public void PrintAll()
        {
            for (int i = 0; i < _reservations.Count; i++)
                Console.WriteLine(_reservations[i]);
        }

        public Reservation? FindReady(LibraryItem item)
        {
            for (int i = 0; i < _reservations.Count; i++)
            {
                if (_reservations[i].Item.Id == item.Id && _reservations[i].IsReady)
                    return _reservations[i];
            }
            return null;
        }

        public List<Reservation> GetAll()
        {
            return new List<Reservation>(_reservations);
        }
    }
}
