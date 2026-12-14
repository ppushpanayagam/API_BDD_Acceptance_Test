@regression
Feature: Verify Login feature
  
  Scenario: Successfully log in with valid credentials
    Given the user set with valid credentials
    When the login POST request is called
    Then the user logged in successfully
    
  Scenario: Failed to log in with invalid username
      Given the user set with invalid username
      When the login POST request is called
      Then the login should fail with "Invalid credentials"
      
  Scenario: Failed to log in with invalid password
      Given the user set with invalid password
      When the login POST request is called
      Then the login should fail with "Invalid credentials"
      
  Scenario: Failed to log in with empty password
        Given the user set with empty credentials
        When the login POST request is called
        Then the login should fail with "Username and password required"      