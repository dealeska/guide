import React, { Component } from 'react';
import { Link } from 'react-router-dom'

export class Adder extends Component {
    static displayName = Adder.name;

    constructor(props) {
        super(props);
        this.state = {
            header: '',
            description: '',
            numberOfSteps: ''
        };
        this.handleChange = this.handleChange.bind(this)
        this.addStep = this.addStep.bind(this);
        this.populateStepData = this.populateStepData.bind(this);
    }

    componentDidMount() {
        if (this.props.step) {
            this.setState({ header: this.props.step.header, description: this.props.step.description, numberOfSteps: this.props.step.numberOfSteps })
        }
    }

    handleChange(event) {
        this.setState({ [event.target.name]: event.target.value });
    }

    async addStep() {
        
            this.setState({ loading: true });
            await this.populateStepData();
    }

    async populateStepData() {
        if (this.props.step) {
            const response = await fetch(`courses/${this.props.id}/steps/${this.props.step.id}`, {
                method: 'POST',
                body: JSON.stringify(this.state),
                headers: {
                    "Content-Type": "Application/json",
                    "Authorization": "Bearer " + window.sessionStorage.getItem('token')
                }
            })
            this.setState({ loading: false });
            if (response.status != 200) {
                if (response.status == 401) {
                    alert("You need authorized!")
                } else {
                    const data = await response.json();
                    alert(data.message)
                }
            }
            this.props.history.push(`/course/${this.props.id}`);
        }
        else {
            const response = await fetch(`courses/${this.props.id}`, {
                method: "PUT",
                body: JSON.stringify(this.state),
                headers: {
                    "Content-Type": "Application/json",
                    "Authorization": "Bearer " + window.sessionStorage.getItem('token')
                }
            });
            if (response.status != 200) {
                if (response.status == 401) {
                    alert("You need authorized!")
                } else {
                    const data = await response.json();
                    alert(data.message)
                }
            } else {
                const data = await response.json();
                this.setState({ loading: false });
                this.props.history.push({
                    pathname: `/course/${this.props.id}/step/${data.id}`,
                    courseId: this.props.id
                })
            }
        }
    }

    render() {
        return (
            <div>
                <div className="card" style={{ "width": "100%" }}>
                    <div className="card-body">
                        <div className="form-row">
                            <div className="form-group col-md-6">
                                <label for="inputName">Header</label>
                                <input type="text" name="header" maxlength="50" onChange={this.handleChange} className="form-control" aria-required="true" id="inputName" placeholder="step" value={this.state.header} />
                            </div>
                            <div className="form-group col-md-6">
                                <label for="inputSubject">Number of step</label>
                                <input type="text" name="numberOfSteps" onChange={this.handleChange} className="form-control" aria-required="true" id="inputSubject" placeholder="1" value={this.state.numberOfSteps} />
                            </div>
                        </div>
                        <div className="form-group">
                            <label for="inputDescription">Description</label>
                            <input type="text" name="description" maxlength="1000" onChange={this.handleChange} className="form-control" id="inputDescription" placeholder="I teach you playing a guitar!" value={this.state.description} />
                        </div>

                        <button className="btn btn-primary" onClick={this.addStep}>Apply</button>
                    </div>
                </div>
            </div>
            )
    }
}