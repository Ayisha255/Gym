import pytest
from unittest import mock
from GymManagementSystem.Controllers.ClassController import ClassController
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


def test_create_class(client):
    """
    Test to ensure that class creation works through the API.
    """
    app = ClassController()  # Inject classController in your app
    response = client.post('/api/v1/classes', json={'name': 'Yoga', 'capacity': 20})
    assert response.status_code == 201  # Created


def test_get_class_schedule(client):
    """
    Test to ensure that class schedule can be retrieved through the API.
    """
    app = ClassController()  # Inject classController in your app
    response = client.get('/api/v1/classes')
    assert response.status_code == 200  # OK
