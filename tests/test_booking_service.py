import pytest
from unittest import mock
from GymManagementSystem.Services.BookingService import BookingService
from GymManagementSystem.Models import Booking

@pytest.fixture
def booking_service():
    mock_context = mock.MagicMock()
    mock_class_service = mock.MagicMock()
    return BookingService(mock_context, mock_class_service)


def test_create_booking_success(booking_service):
    """
    Test to ensure a booking can be created successfully if slots are available.
    """
    booking_service._class_service.GetAvailableCapacity.return_value = 1
    mock_context.Bookings.Add.return_value = None
    booking = booking_service.CreateBooking(1, 'User123')
    assert booking.ClassId == 1
    assert booking.UserId == 'User123'
    booking_service._class_service.UpdateClass.assert_called_once()


def test_create_booking_no_slots(booking_service):
    """
    Test to ensure that creating a booking with no available slots raises an error.
    """
    booking_service._class_service.GetAvailableCapacity.return_value = 0
    with pytest.raises(InvalidOperationException):
        booking_service.CreateBooking(1, 'User123')



def test_cancel_booking_success(booking_service):
    """
    Test to ensure a booking can be cancelled successfully.
    """
    mock_booking = Booking(Id=1)
    booking_service._context.Bookings.Find.return_value = mock_booking
    booking_service.CancelBooking(1)
    booking_service._context.Bookings.Remove.assert_called_once_with(mock_booking)
    booking_service._context.SaveChanges.assert_called_once()


def test_cancel_booking_not_found(booking_service):
    """
    Test to ensure cancelling a non-existent booking raises an error.
    """
    booking_service._context.Bookings.Find.return_value = None
    with pytest.raises(InvalidOperationException):
        booking_service.CancelBooking(99)
