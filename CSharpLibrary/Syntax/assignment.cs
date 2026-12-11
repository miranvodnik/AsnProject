//
//	This file was generated with ANGLR compiler
//
using System;
using System.Runtime.Serialization;
using System.Collections.Generic;

using Anglr.Parser.Core;
using Anglr.Parser.SyntaxTree;
using Anglr.Parser.Walker;
namespace Csharp.Parser
{
	//
	// class associated with syntax rule assignment
	//

	[DataContract]
	public class	assignment : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule assignment
		public enum production_kind : ushort	// enumerated production(s) of syntax rule assignment
		{
			g_assignment_1 = 1,	// unary-expression assignment-operator expression

		};
		#endregion
		#region production markers associated with the syntax rule assignment

		// markers associated with production: assignment -> unary-expression assignment-operator expression

		public enum production_marker_1 : ushort
		{
			m_unary_expression,
			m_assignment_operator,
			m_expression,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule assignment

		// Constructor declaration(s) associated with production(s) of syntax rule assignment

		//
		// Constructor associated with the following production(s)
		// assignment -> unary-expression assignment-operator expression

		//

		public assignment (unary_expression p_unary_expression, assignment_operator p_assignment_operator, expression p_expression) : base ((uint) ProductionID._assignment_ID, (uint) production_kind.g_assignment_1)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
			children[0] = m_unary_expression = p_unary_expression;
			children[1] = m_assignment_operator = p_assignment_operator;
			children[2] = m_expression = p_expression;
		}

		public assignment () { }

		// Copy constructor

		public assignment (assignment p_assignment) : base (p_assignment.id, p_assignment.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_assignment.appInfo;
			switch ((production_kind) p_assignment.kind)
			{
				case production_kind.g_assignment_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
					if ((children [0] = m_unary_expression = (p_assignment.m_unary_expression != null) ? new unary_expression (p_assignment.m_unary_expression) : null) != null) m_unary_expression.parent = this;
					if ((children [1] = m_assignment_operator = (p_assignment.m_assignment_operator != null) ? new assignment_operator (p_assignment.m_assignment_operator) : null) != null) m_assignment_operator.parent = this;
					if ((children [2] = m_expression = (p_assignment.m_expression != null) ? new expression (p_assignment.m_expression) : null) != null) m_expression.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "assignment" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new assignment (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_unary_expression?.Dispose ();
			m_assignment_operator?.Dispose ();
			m_expression?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule assignment

		// Content changing function(s) associated with production(s) of syntax rule assignment

		//
		// Content changing function associated with following production(s)
		// assignment -> unary-expression assignment-operator expression

		//

		public void change(unary_expression p_unary_expression, assignment_operator p_assignment_operator, expression p_expression)
		{
			_init ();
			this.kind = (uint) production_kind.g_assignment_1;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
			children [0] = m_unary_expression = p_unary_expression;
			children [1] = m_assignment_operator = p_assignment_operator;
			children [2] = m_expression = p_expression;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule assignment
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_unary_expression != null) && m_unary_expression.checkInclusion (element) ||
				(m_assignment_operator != null) && m_assignment_operator.checkInclusion (element) ||
				(m_expression != null) && m_expression.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule assignment

		//
		// emit production tree node associated with any production of syntax rule assignment
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_assignment_1:
					// emit syntax tree node associated with production
					// assignment: unary-expression assignment-operator expression

					s += m_unary_expression.Emit (depth - 1);
					s += " ";
					s += m_assignment_operator.Emit (depth - 1);
					s += " ";
					s += m_expression.Emit (depth - 1);
				break;
			}
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule assignment
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "assignment (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_assignment_1:
					// emit syntax tree node associated with production
					// assignment: unary-expression assignment-operator expression

					s += m_unary_expression.EmitProductionTree (depth - 1);
					s += ' ';
					s += m_assignment_operator.EmitProductionTree (depth - 1);
					s += ' ';
					s += m_expression.EmitProductionTree (depth - 1);
				break;
			}
			s += ")";
			return s;
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule assignment

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule assignment with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			assignment.production_kind kind = (assignment.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case assignment.production_kind.g_assignment_1:
					// traverse syntax tree node associated with production
					// assignment: unary-expression assignment-operator expression

						m_unary_expression.Visit (visitor, appData);
						m_assignment_operator.Visit (visitor, appData);
						m_expression.Visit (visitor, appData);
				break;
			}
			visitor (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, this, appData);
		}

		// reparent sub-tree

		public override void reparent (SyntaxTreeBase parent)
		{
			this.parent = parent;

			m_unary_expression?.reparent (this);
			m_assignment_operator?.reparent (this);
			m_expression?.reparent (this);
		}

		//
		// initialize object associated with syntax rule assignment
		//

		public void _init ()
		{
			m_unary_expression = null;
			m_assignment_operator = null;
			m_expression = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule assignment

		// counter of all nodes associated with syntax rule assignment
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule assignment
		[DataMember (Name = "m_unary_expression")] public unary_expression m_unary_expression { get; private set; }
		[DataMember (Name = "m_assignment_operator")] public assignment_operator m_assignment_operator { get; private set; }
		[DataMember (Name = "m_expression")] public expression m_expression { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule assignment

		// delegate function (callback) prototype associated with syntax rule assignment
		public delegate bool assignment_Callback (SyntaxTreeCallbackReason reason, assignment.production_kind kind, assignment p_assignment);

		// event associated with syntax rule assignment
		public event assignment_Callback assignment_Event;

		// event trigger associated with syntax rule assignment
		public bool Raise_assignment_Event (SyntaxTreeCallbackReason reason, assignment.production_kind kind, assignment p_assignment)
		{
			bool? status = assignment_Event?.Invoke (reason, kind, p_assignment);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule assignment
		//
		// traverse syntax tree node associated with any production of syntax rule assignment
		//

		public void Traverse (assignment p_assignment)
		{
			if (p_assignment.isLocked())
				return;
			p_assignment.dolock();
			assignment.production_kind kind = (assignment.production_kind) p_assignment.kind;
			p_assignment.turn_reset ();
			if (Raise_assignment_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_assignment))
			switch (kind)
			{
				case assignment.production_kind.g_assignment_1:
					// traverse syntax tree node associated with production
					// assignment: unary-expression assignment-operator expression

					if (Raise_assignment_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_assignment))
						Traverse (p_assignment.m_unary_expression);
					p_assignment.turn_inc ();
					if (Raise_assignment_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_assignment))
						Traverse (p_assignment.m_assignment_operator);
					p_assignment.turn_inc ();
					if (Raise_assignment_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_assignment))
						Traverse (p_assignment.m_expression);
					p_assignment.turn_inc ();
					Raise_assignment_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_assignment);
				break;
			}
			Raise_assignment_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_assignment);
			p_assignment.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule assignment
		//

		public void TraverseCommon (assignment p_assignment)
		{
			assignment.production_kind kind = (assignment.production_kind) p_assignment.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_assignment))
			switch (kind)
			{
				case assignment.production_kind.g_assignment_1:
					// traverse syntax tree node associated with production
					// assignment: unary-expression assignment-operator expression

						TraverseCommon (p_assignment.m_unary_expression);
						TraverseCommon (p_assignment.m_assignment_operator);
						TraverseCommon (p_assignment.m_expression);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_assignment);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule assignment

		//
		// create syntax tree node associated with production
		// assignment: unary-expression assignment-operator expression

		//

		public assignment assignment_1 (unary_expression p_unary_expression, assignment_operator p_assignment_operator, expression p_expression)
		{
			assignment p_assignment_ref = new assignment(p_unary_expression, p_assignment_operator, p_expression);
			p_unary_expression.parent = p_assignment_ref;
			p_assignment_operator.parent = p_assignment_ref;
			p_expression.parent = p_assignment_ref;
			Raise_assignment_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, assignment.production_kind.g_assignment_1, p_assignment_ref);
			return p_assignment_ref;
		}
		#endregion
	};
}
