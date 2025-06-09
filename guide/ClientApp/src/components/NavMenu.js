import React, { Component } from 'react';
import { Collapse, Container, Navbar, NavbarBrand, NavbarToggler, NavItem, NavLink } from 'reactstrap';
import { Link } from 'react-router-dom';
import Modal from 'react-bootstrap/Modal'

import './NavMenu.css';
import './ColorsSheet.css'

export class NavMenu extends Component {
  static displayName = NavMenu.name;

  constructor (props) {
    super(props);

    this.toggleNavbar = this.toggleNavbar.bind(this);
    this.state = {
        collapsed: true,
        isDialogOpen: false,
        username: '',
        password: '',
        isAuthenticated: false
      };
      this.handleChange = this.handleChange.bind(this)
      this.openDialog = this.openDialog.bind(this);
      this.handleClose = this.handleClose.bind(this);
      this.auth = this.auth.bind(this);
      this.logOut = this.logOut.bind(this);
      this.reg = this.reg.bind(this)
    }
    componentDidMount() {
        if (window.sessionStorage.getItem('token')) {
            this.setState({ isAuthenticated: true })
        }
    }
    openDialog() {
        this.setState({ isDialogOpen: true })
    }

    handleChange(event) {
        this.setState({ [event.target.name]: event.target.value });
    }

    handleClose() {
        this.setState({ isDialogOpen: false })
    }

    async reg() {
        const user = {
            login: this.state.username,
            password: this.state.password,
            role: null
        }
        const result = await fetch('auth/register', {
            method: 'PUT',
            body: JSON.stringify(user),
            headers: {
                "Content-Type": "application/json"
            }
        })
        if (result.status != 200) {
            if (result.status == 401) {
                alert("You need authorized!")
            } else {
                const data = await result.json();
                alert(data.message)
            }
        } else {
            const data = await result.json();
            console.log(data.message)
            alert("Register seccessful. Please log in");
        }
    }

    async auth() {
        const res = await this.getUser();
        if (res) {
            this.setState({ isAuthenticated: true })
            alert("Hello!")
        }
        else {
            alert("User with this data does not exist. Try again")
        }
    }

    logOut() {
        this.setState({ isAuthenticated: false }) 
        window.sessionStorage.removeItem('token')
        window.sessionStorage.removeItem('username')
        if (window.sessionStorage.getItem('role')) {
            window.sessionStorage.removeItem('role')
        }
    }

    async getUser() {
        const user = {
            login: this.state.username,
            password: this.state.password,
            role: null
        }
        const result = await fetch('auth/token', {
            method: 'POST',
            body: JSON.stringify(user),
            headers: {
                "Content-Type": "application/json"
            }
        })
        if (result.status == 418) {
            return false;
        }
        else {
            const data = await result.json();
            console.log(data)
            window.sessionStorage.setItem('token', data.access_token);
            window.sessionStorage.setItem('username', data.username);
            if (data.role == 'admin') {
                window.sessionStorage.setItem('role', data.role);
            }
            this.handleClose()
            return true;
        }
    }


  toggleNavbar () {
    this.setState({
      collapsed: !this.state.collapsed
    });
  }

  render () {
      return (
        <div>
      <header>
        <Navbar className="navMenu navbar-expand-sm navbar-toggleable-sm ng-white box-shadow" light>
          <Container>
            <NavbarBrand tag={Link} id="nav" to="/">Guide</NavbarBrand>
            <NavbarToggler onClick={this.toggleNavbar} className="mr-2" />
            <Collapse className="d-sm-inline-flex flex-sm-row-reverse" isOpen={!this.state.collapsed} navbar>
              <ul className="navbar-nav flex-grow">
                <NavItem>
                   <NavLink tag={Link} id="nav" to="/">Home</NavLink>
                </NavItem>
                <NavItem>
                   <NavLink tag={Link} id="nav" to="/create">Create course</NavLink>
                </NavItem>
                <NavItem>
                                      <NavLink tag={Link} id="nav" to="/mycourses">My courses</NavLink>
                </NavItem>
                                  <NavItem>
                                      {!this.state.isAuthenticated ?
                                          <button className="btn btn-light" onClick={this.openDialog}>Log in</button>
                                          : <button className="btn btn-light" onClick={this.logOut}>Log out</button>
                                }
                </NavItem>
              </ul>
            </Collapse>
          </Container>
        </Navbar>
        </header>
        {
                  this.state.isDialogOpen &&
                  <Modal show={this.state.isDialogOpen} onHide={this.handleClose}>
                      <Modal.Header closeButton>
                          <Modal.Title>Authentication</Modal.Title>
                      </Modal.Header>
                      <Modal.Body>
                          <div className="form-group">
                              <label for="inputUsername">Username</label>
                              <input
                                  type="text"
                                  name="username"
                                  maxlength="70"
                                  onChange={this.handleChange}
                                  className="form-control"
                                  id="inputUsername"
                                  placeholder="username" />
                          </div>
                          <div className="form-group">
                              <label for="inputPassword">Password</label>
                              <input
                                  type="password"
                                  name="password"
                                  maxlength="64"
                                  onChange={this.handleChange}
                                  className="form-control"
                                  id="inputPassword"
                                  placeholder="password" />
                          </div>
                      </Modal.Body>
                      <Modal.Footer>
                          <button className="btn" variant="secondary" onClick={this.handleClose}>
                              Close
                          </button>
                          <button className="btn btn-primary" variant="primary" onClick={this.auth}>
                              Log in
                          </button>
                          <button className="btn btn-warning" variant="primary" onClick={this.reg}>
                              Register
                          </button>
                      </Modal.Footer>
                  </Modal>
      }
      </div>
    );
  }
}
