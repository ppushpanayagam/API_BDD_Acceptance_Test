Feature: Verify Login feature
  
  Scenario: Successfully logged in with valid credentials
    Given User set with valid credentials
    When the login POST request is called
    Then the user logged in successfully