import pytest
from unittest import mock
from GymManagementSystem.Controllers.BookingController import BookingController
from FastApi import FastAPI
from starlette.testclient import TestClient

@pytest.fixture
def client():
    """
    Create a new FastAPI test client for testing.
    """
    app = FastAPI()
    client = TestClient(app)
    return client


def test_book_class(client):
    """
    Test to ensure that booking a class works through the API.
    """
    app = BookingController()  # Inject bookingController in your app
    response = client.post('/api/v1/bookings', json={'classId': 1, 'userId': 'User123'})
    assert response.status_code == 201  # Created


def test_cancel_booking(client):
    """
    Test to ensure that cancelling a booking works through the API.
    """
    app = BookingController()  # Inject bookingController in your app
    response = client.delete('/api/v1/bookings/1')
    assert response.status_code == 204  # No Content
