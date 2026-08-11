import pytest
from unittest import mock
from GymManagementSystem.Services.ClassService import ClassService
from GymManagementSystem.Models import Class

@pytest.fixture
def class_service():
    mock_context = mock.MagicMock()
    return ClassService(mock_context)


def test_create_class(class_service):
    """
    Test to ensure creating a class works as expected.
    """
    mock_context = class_service._context
    mock_context.Classes.Add.return_value = None
    returned_class = class_service.CreateClass('Yoga', '2023-08-01T10:00:00', 20)
    mock_context.SaveChanges.assert_called_once()
    assert returned_class.Name == 'Yoga'
    assert returned_class.Capacity == 20


def test_get_class(class_service):
    """
    Test to ensure getting a class by id works.
    """
    mock_context = class_service._context
    mock_class = Class(Id=1, Name='Yoga', Capacity=20)
    mock_context.Classes.FirstOrDefault.return_value = mock_class
    returned_class = class_service.GetClass(1)
    assert returned_class.Name == 'Yoga'


def test_get_available_capacity(class_service):
    """
    Test to check available capacity calculation returns correct value.
    """
    mock_class = Class(Id=1, Name='Yoga', Capacity=20, BookedSlots=5)
    class_service._context.Classes.FirstOrDefault.return_value = mock_class
    available_capacity = class_service.GetAvailableCapacity(1)
    assert available_capacity == 15


def test_update_class(class_service):
    """
    Test to ensure class update works correctly.
    """
    mock_class = Class(Id=1, Name='Yoga', Capacity=20)
    mock_context = class_service._context
    mock_context.Classes.Update.return_value = None
    class_service.UpdateClass(mock_class)
    mock_context.SaveChanges.assert_called_once()


def test_get_class_not_found(class_service):
    """
    Test to ensure that getting a non-existing class returns null.
    """
    class_service._context.Classes.FirstOrDefault.return_value = None
    result = class_service.GetClass(100)
    assert result is None
