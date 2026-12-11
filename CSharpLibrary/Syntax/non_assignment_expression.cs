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
	// class associated with syntax rule non-assignment-expression
	//

	[DataContract]
	public class	non_assignment_expression : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule non-assignment-expression
		public enum production_kind : ushort	// enumerated production(s) of syntax rule non-assignment-expression
		{
			g_non_assignment_expression_1 = 1,	// declaration-expression

			g_non_assignment_expression_2 = 2,	// conditional-expression

			g_non_assignment_expression_3 = 3,	// lambda-expression

			g_non_assignment_expression_4 = 4,	// query-expression

		};
		#endregion
		#region production markers associated with the syntax rule non-assignment-expression

		// markers associated with production: non-assignment-expression -> declaration-expression

		public enum production_marker_1 : ushort
		{
			m_declaration_expression,
			final
		};

		// markers associated with production: non-assignment-expression -> conditional-expression

		public enum production_marker_2 : ushort
		{
			m_conditional_expression,
			final
		};

		// markers associated with production: non-assignment-expression -> lambda-expression

		public enum production_marker_3 : ushort
		{
			m_lambda_expression,
			final
		};

		// markers associated with production: non-assignment-expression -> query-expression

		public enum production_marker_4 : ushort
		{
			m_query_expression,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule non-assignment-expression

		// Constructor declaration(s) associated with production(s) of syntax rule non-assignment-expression

		//
		// Constructor associated with the following production(s)
		// non-assignment-expression -> declaration-expression

		//

		public non_assignment_expression (declaration_expression p_declaration_expression) : base ((uint) ProductionID._non_assignment_expression_ID, (uint) production_kind.g_non_assignment_expression_1)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_declaration_expression = p_declaration_expression;
		}

		//
		// Constructor associated with the following production(s)
		// non-assignment-expression -> conditional-expression

		//

		public non_assignment_expression (conditional_expression p_conditional_expression) : base ((uint) ProductionID._non_assignment_expression_ID, (uint) production_kind.g_non_assignment_expression_2)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_conditional_expression = p_conditional_expression;
		}

		//
		// Constructor associated with the following production(s)
		// non-assignment-expression -> lambda-expression

		//

		public non_assignment_expression (lambda_expression p_lambda_expression) : base ((uint) ProductionID._non_assignment_expression_ID, (uint) production_kind.g_non_assignment_expression_3)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_lambda_expression = p_lambda_expression;
		}

		//
		// Constructor associated with the following production(s)
		// non-assignment-expression -> query-expression

		//

		public non_assignment_expression (query_expression p_query_expression) : base ((uint) ProductionID._non_assignment_expression_ID, (uint) production_kind.g_non_assignment_expression_4)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_query_expression = p_query_expression;
		}

		public non_assignment_expression () { }

		// Copy constructor

		public non_assignment_expression (non_assignment_expression p_non_assignment_expression) : base (p_non_assignment_expression.id, p_non_assignment_expression.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_non_assignment_expression.appInfo;
			switch ((production_kind) p_non_assignment_expression.kind)
			{
				case production_kind.g_non_assignment_expression_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_declaration_expression = (p_non_assignment_expression.m_declaration_expression != null) ? new declaration_expression (p_non_assignment_expression.m_declaration_expression) : null) != null) m_declaration_expression.parent = this;
					break;
				case production_kind.g_non_assignment_expression_2:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_conditional_expression = (p_non_assignment_expression.m_conditional_expression != null) ? new conditional_expression (p_non_assignment_expression.m_conditional_expression) : null) != null) m_conditional_expression.parent = this;
					break;
				case production_kind.g_non_assignment_expression_3:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_lambda_expression = (p_non_assignment_expression.m_lambda_expression != null) ? new lambda_expression (p_non_assignment_expression.m_lambda_expression) : null) != null) m_lambda_expression.parent = this;
					break;
				case production_kind.g_non_assignment_expression_4:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_query_expression = (p_non_assignment_expression.m_query_expression != null) ? new query_expression (p_non_assignment_expression.m_query_expression) : null) != null) m_query_expression.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "non_assignment_expression" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new non_assignment_expression (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_declaration_expression?.Dispose ();
			m_conditional_expression?.Dispose ();
			m_lambda_expression?.Dispose ();
			m_query_expression?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule non-assignment-expression

		// Content changing function(s) associated with production(s) of syntax rule non-assignment-expression

		//
		// Content changing function associated with following production(s)
		// non-assignment-expression -> declaration-expression

		//

		public void change(declaration_expression p_declaration_expression)
		{
			_init ();
			this.kind = (uint) production_kind.g_non_assignment_expression_1;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_declaration_expression = p_declaration_expression;
			reparent (parent);
		}

		//
		// Content changing function associated with following production(s)
		// non-assignment-expression -> conditional-expression

		//

		public void change(conditional_expression p_conditional_expression)
		{
			_init ();
			this.kind = (uint) production_kind.g_non_assignment_expression_2;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_conditional_expression = p_conditional_expression;
			reparent (parent);
		}

		//
		// Content changing function associated with following production(s)
		// non-assignment-expression -> lambda-expression

		//

		public void change(lambda_expression p_lambda_expression)
		{
			_init ();
			this.kind = (uint) production_kind.g_non_assignment_expression_3;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_lambda_expression = p_lambda_expression;
			reparent (parent);
		}

		//
		// Content changing function associated with following production(s)
		// non-assignment-expression -> query-expression

		//

		public void change(query_expression p_query_expression)
		{
			_init ();
			this.kind = (uint) production_kind.g_non_assignment_expression_4;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_query_expression = p_query_expression;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule non-assignment-expression
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_declaration_expression != null) && m_declaration_expression.checkInclusion (element) ||
				(m_conditional_expression != null) && m_conditional_expression.checkInclusion (element) ||
				(m_lambda_expression != null) && m_lambda_expression.checkInclusion (element) ||
				(m_query_expression != null) && m_query_expression.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule non-assignment-expression

		//
		// emit production tree node associated with any production of syntax rule non-assignment-expression
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_non_assignment_expression_1:
					// emit syntax tree node associated with production
					// non-assignment-expression: declaration-expression

					s += m_declaration_expression.Emit (depth - 1);
				break;
				case production_kind.g_non_assignment_expression_2:
					// emit syntax tree node associated with production
					// non-assignment-expression: conditional-expression

					s += m_conditional_expression.Emit (depth - 1);
				break;
				case production_kind.g_non_assignment_expression_3:
					// emit syntax tree node associated with production
					// non-assignment-expression: lambda-expression

					s += m_lambda_expression.Emit (depth - 1);
				break;
				case production_kind.g_non_assignment_expression_4:
					// emit syntax tree node associated with production
					// non-assignment-expression: query-expression

					s += m_query_expression.Emit (depth - 1);
				break;
			}
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule non-assignment-expression
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "non_assignment_expression (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_non_assignment_expression_1:
					// emit syntax tree node associated with production
					// non-assignment-expression: declaration-expression

					s += m_declaration_expression.EmitProductionTree (depth - 1);
				break;
				case production_kind.g_non_assignment_expression_2:
					// emit syntax tree node associated with production
					// non-assignment-expression: conditional-expression

					s += m_conditional_expression.EmitProductionTree (depth - 1);
				break;
				case production_kind.g_non_assignment_expression_3:
					// emit syntax tree node associated with production
					// non-assignment-expression: lambda-expression

					s += m_lambda_expression.EmitProductionTree (depth - 1);
				break;
				case production_kind.g_non_assignment_expression_4:
					// emit syntax tree node associated with production
					// non-assignment-expression: query-expression

					s += m_query_expression.EmitProductionTree (depth - 1);
				break;
			}
			s += ")";
			return s;
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule non-assignment-expression

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule non-assignment-expression with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			non_assignment_expression.production_kind kind = (non_assignment_expression.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case non_assignment_expression.production_kind.g_non_assignment_expression_1:
					// traverse syntax tree node associated with production
					// non-assignment-expression: declaration-expression

						m_declaration_expression.Visit (visitor, appData);
				break;
				case non_assignment_expression.production_kind.g_non_assignment_expression_2:
					// traverse syntax tree node associated with production
					// non-assignment-expression: conditional-expression

						m_conditional_expression.Visit (visitor, appData);
				break;
				case non_assignment_expression.production_kind.g_non_assignment_expression_3:
					// traverse syntax tree node associated with production
					// non-assignment-expression: lambda-expression

						m_lambda_expression.Visit (visitor, appData);
				break;
				case non_assignment_expression.production_kind.g_non_assignment_expression_4:
					// traverse syntax tree node associated with production
					// non-assignment-expression: query-expression

						m_query_expression.Visit (visitor, appData);
				break;
			}
			visitor (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, this, appData);
		}

		// reparent sub-tree

		public override void reparent (SyntaxTreeBase parent)
		{
			this.parent = parent;

			m_declaration_expression?.reparent (this);
			m_conditional_expression?.reparent (this);
			m_lambda_expression?.reparent (this);
			m_query_expression?.reparent (this);
		}

		//
		// initialize object associated with syntax rule non-assignment-expression
		//

		public void _init ()
		{
			m_declaration_expression = null;
			m_conditional_expression = null;
			m_lambda_expression = null;
			m_query_expression = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule non-assignment-expression

		// counter of all nodes associated with syntax rule non-assignment-expression
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule non-assignment-expression
		[DataMember (Name = "m_declaration_expression")] public declaration_expression m_declaration_expression { get; private set; }
		[DataMember (Name = "m_conditional_expression")] public conditional_expression m_conditional_expression { get; private set; }
		[DataMember (Name = "m_lambda_expression")] public lambda_expression m_lambda_expression { get; private set; }
		[DataMember (Name = "m_query_expression")] public query_expression m_query_expression { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule non-assignment-expression

		// delegate function (callback) prototype associated with syntax rule non-assignment-expression
		public delegate bool non_assignment_expression_Callback (SyntaxTreeCallbackReason reason, non_assignment_expression.production_kind kind, non_assignment_expression p_non_assignment_expression);

		// event associated with syntax rule non-assignment-expression
		public event non_assignment_expression_Callback non_assignment_expression_Event;

		// event trigger associated with syntax rule non-assignment-expression
		public bool Raise_non_assignment_expression_Event (SyntaxTreeCallbackReason reason, non_assignment_expression.production_kind kind, non_assignment_expression p_non_assignment_expression)
		{
			bool? status = non_assignment_expression_Event?.Invoke (reason, kind, p_non_assignment_expression);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule non-assignment-expression
		//
		// traverse syntax tree node associated with any production of syntax rule non-assignment-expression
		//

		public void Traverse (non_assignment_expression p_non_assignment_expression)
		{
			if (p_non_assignment_expression.isLocked())
				return;
			p_non_assignment_expression.dolock();
			non_assignment_expression.production_kind kind = (non_assignment_expression.production_kind) p_non_assignment_expression.kind;
			p_non_assignment_expression.turn_reset ();
			if (Raise_non_assignment_expression_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_non_assignment_expression))
			switch (kind)
			{
				case non_assignment_expression.production_kind.g_non_assignment_expression_1:
					// traverse syntax tree node associated with production
					// non-assignment-expression: declaration-expression

					if (Raise_non_assignment_expression_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_non_assignment_expression))
						Traverse (p_non_assignment_expression.m_declaration_expression);
					p_non_assignment_expression.turn_inc ();
					Raise_non_assignment_expression_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_non_assignment_expression);
				break;
				case non_assignment_expression.production_kind.g_non_assignment_expression_2:
					// traverse syntax tree node associated with production
					// non-assignment-expression: conditional-expression

					if (Raise_non_assignment_expression_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_non_assignment_expression))
						Traverse (p_non_assignment_expression.m_conditional_expression);
					p_non_assignment_expression.turn_inc ();
					Raise_non_assignment_expression_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_non_assignment_expression);
				break;
				case non_assignment_expression.production_kind.g_non_assignment_expression_3:
					// traverse syntax tree node associated with production
					// non-assignment-expression: lambda-expression

					if (Raise_non_assignment_expression_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_non_assignment_expression))
						Traverse (p_non_assignment_expression.m_lambda_expression);
					p_non_assignment_expression.turn_inc ();
					Raise_non_assignment_expression_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_non_assignment_expression);
				break;
				case non_assignment_expression.production_kind.g_non_assignment_expression_4:
					// traverse syntax tree node associated with production
					// non-assignment-expression: query-expression

					if (Raise_non_assignment_expression_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_non_assignment_expression))
						Traverse (p_non_assignment_expression.m_query_expression);
					p_non_assignment_expression.turn_inc ();
					Raise_non_assignment_expression_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_non_assignment_expression);
				break;
			}
			Raise_non_assignment_expression_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_non_assignment_expression);
			p_non_assignment_expression.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule non-assignment-expression
		//

		public void TraverseCommon (non_assignment_expression p_non_assignment_expression)
		{
			non_assignment_expression.production_kind kind = (non_assignment_expression.production_kind) p_non_assignment_expression.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_non_assignment_expression))
			switch (kind)
			{
				case non_assignment_expression.production_kind.g_non_assignment_expression_1:
					// traverse syntax tree node associated with production
					// non-assignment-expression: declaration-expression

						TraverseCommon (p_non_assignment_expression.m_declaration_expression);
				break;
				case non_assignment_expression.production_kind.g_non_assignment_expression_2:
					// traverse syntax tree node associated with production
					// non-assignment-expression: conditional-expression

						TraverseCommon (p_non_assignment_expression.m_conditional_expression);
				break;
				case non_assignment_expression.production_kind.g_non_assignment_expression_3:
					// traverse syntax tree node associated with production
					// non-assignment-expression: lambda-expression

						TraverseCommon (p_non_assignment_expression.m_lambda_expression);
				break;
				case non_assignment_expression.production_kind.g_non_assignment_expression_4:
					// traverse syntax tree node associated with production
					// non-assignment-expression: query-expression

						TraverseCommon (p_non_assignment_expression.m_query_expression);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_non_assignment_expression);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule non-assignment-expression

		//
		// create syntax tree node associated with production
		// non-assignment-expression: declaration-expression

		//

		public non_assignment_expression non_assignment_expression_1 (declaration_expression p_declaration_expression)
		{
			non_assignment_expression p_non_assignment_expression_ref = new non_assignment_expression(p_declaration_expression);
			p_declaration_expression.parent = p_non_assignment_expression_ref;
			Raise_non_assignment_expression_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, non_assignment_expression.production_kind.g_non_assignment_expression_1, p_non_assignment_expression_ref);
			return p_non_assignment_expression_ref;
		}

		//
		// create syntax tree node associated with production
		// non-assignment-expression: conditional-expression

		//

		public non_assignment_expression non_assignment_expression_2 (conditional_expression p_conditional_expression)
		{
			non_assignment_expression p_non_assignment_expression_ref = new non_assignment_expression(p_conditional_expression);
			p_conditional_expression.parent = p_non_assignment_expression_ref;
			Raise_non_assignment_expression_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, non_assignment_expression.production_kind.g_non_assignment_expression_2, p_non_assignment_expression_ref);
			return p_non_assignment_expression_ref;
		}

		//
		// create syntax tree node associated with production
		// non-assignment-expression: lambda-expression

		//

		public non_assignment_expression non_assignment_expression_3 (lambda_expression p_lambda_expression)
		{
			non_assignment_expression p_non_assignment_expression_ref = new non_assignment_expression(p_lambda_expression);
			p_lambda_expression.parent = p_non_assignment_expression_ref;
			Raise_non_assignment_expression_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, non_assignment_expression.production_kind.g_non_assignment_expression_3, p_non_assignment_expression_ref);
			return p_non_assignment_expression_ref;
		}

		//
		// create syntax tree node associated with production
		// non-assignment-expression: query-expression

		//

		public non_assignment_expression non_assignment_expression_4 (query_expression p_query_expression)
		{
			non_assignment_expression p_non_assignment_expression_ref = new non_assignment_expression(p_query_expression);
			p_query_expression.parent = p_non_assignment_expression_ref;
			Raise_non_assignment_expression_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, non_assignment_expression.production_kind.g_non_assignment_expression_4, p_non_assignment_expression_ref);
			return p_non_assignment_expression_ref;
		}
		#endregion
	};
}
