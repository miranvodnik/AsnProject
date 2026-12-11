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
	// class associated with syntax rule primary-expression
	//

	[DataContract]
	public class	primary_expression : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule primary-expression
		public enum production_kind : ushort	// enumerated production(s) of syntax rule primary-expression
		{
			g_primary_expression_1 = 1,	// primary-no-array-creation-expression

			g_primary_expression_2 = 2,	// array-creation-expression

		};
		#endregion
		#region production markers associated with the syntax rule primary-expression

		// markers associated with production: primary-expression -> primary-no-array-creation-expression

		public enum production_marker_1 : ushort
		{
			m_primary_no_array_creation_expression,
			final
		};

		// markers associated with production: primary-expression -> array-creation-expression

		public enum production_marker_2 : ushort
		{
			m_array_creation_expression,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule primary-expression

		// Constructor declaration(s) associated with production(s) of syntax rule primary-expression

		//
		// Constructor associated with the following production(s)
		// primary-expression -> primary-no-array-creation-expression

		//

		public primary_expression (primary_no_array_creation_expression p_primary_no_array_creation_expression) : base ((uint) ProductionID._primary_expression_ID, (uint) production_kind.g_primary_expression_1)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_primary_no_array_creation_expression = p_primary_no_array_creation_expression;
		}

		//
		// Constructor associated with the following production(s)
		// primary-expression -> array-creation-expression

		//

		public primary_expression (array_creation_expression p_array_creation_expression) : base ((uint) ProductionID._primary_expression_ID, (uint) production_kind.g_primary_expression_2)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_array_creation_expression = p_array_creation_expression;
		}

		public primary_expression () { }

		// Copy constructor

		public primary_expression (primary_expression p_primary_expression) : base (p_primary_expression.id, p_primary_expression.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_primary_expression.appInfo;
			switch ((production_kind) p_primary_expression.kind)
			{
				case production_kind.g_primary_expression_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_primary_no_array_creation_expression = (p_primary_expression.m_primary_no_array_creation_expression != null) ? new primary_no_array_creation_expression (p_primary_expression.m_primary_no_array_creation_expression) : null) != null) m_primary_no_array_creation_expression.parent = this;
					break;
				case production_kind.g_primary_expression_2:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_array_creation_expression = (p_primary_expression.m_array_creation_expression != null) ? new array_creation_expression (p_primary_expression.m_array_creation_expression) : null) != null) m_array_creation_expression.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "primary_expression" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new primary_expression (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_primary_no_array_creation_expression?.Dispose ();
			m_array_creation_expression?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule primary-expression

		// Content changing function(s) associated with production(s) of syntax rule primary-expression

		//
		// Content changing function associated with following production(s)
		// primary-expression -> primary-no-array-creation-expression

		//

		public void change(primary_no_array_creation_expression p_primary_no_array_creation_expression)
		{
			_init ();
			this.kind = (uint) production_kind.g_primary_expression_1;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_primary_no_array_creation_expression = p_primary_no_array_creation_expression;
			reparent (parent);
		}

		//
		// Content changing function associated with following production(s)
		// primary-expression -> array-creation-expression

		//

		public void change(array_creation_expression p_array_creation_expression)
		{
			_init ();
			this.kind = (uint) production_kind.g_primary_expression_2;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_array_creation_expression = p_array_creation_expression;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule primary-expression
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_primary_no_array_creation_expression != null) && m_primary_no_array_creation_expression.checkInclusion (element) ||
				(m_array_creation_expression != null) && m_array_creation_expression.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule primary-expression

		//
		// emit production tree node associated with any production of syntax rule primary-expression
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_primary_expression_1:
					// emit syntax tree node associated with production
					// primary-expression: primary-no-array-creation-expression

					s += m_primary_no_array_creation_expression.Emit (depth - 1);
				break;
				case production_kind.g_primary_expression_2:
					// emit syntax tree node associated with production
					// primary-expression: array-creation-expression

					s += m_array_creation_expression.Emit (depth - 1);
				break;
			}
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule primary-expression
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "primary_expression (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_primary_expression_1:
					// emit syntax tree node associated with production
					// primary-expression: primary-no-array-creation-expression

					s += m_primary_no_array_creation_expression.EmitProductionTree (depth - 1);
				break;
				case production_kind.g_primary_expression_2:
					// emit syntax tree node associated with production
					// primary-expression: array-creation-expression

					s += m_array_creation_expression.EmitProductionTree (depth - 1);
				break;
			}
			s += ")";
			return s;
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule primary-expression

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule primary-expression with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			primary_expression.production_kind kind = (primary_expression.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case primary_expression.production_kind.g_primary_expression_1:
					// traverse syntax tree node associated with production
					// primary-expression: primary-no-array-creation-expression

						m_primary_no_array_creation_expression.Visit (visitor, appData);
				break;
				case primary_expression.production_kind.g_primary_expression_2:
					// traverse syntax tree node associated with production
					// primary-expression: array-creation-expression

						m_array_creation_expression.Visit (visitor, appData);
				break;
			}
			visitor (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, this, appData);
		}

		// reparent sub-tree

		public override void reparent (SyntaxTreeBase parent)
		{
			this.parent = parent;

			m_primary_no_array_creation_expression?.reparent (this);
			m_array_creation_expression?.reparent (this);
		}

		//
		// initialize object associated with syntax rule primary-expression
		//

		public void _init ()
		{
			m_primary_no_array_creation_expression = null;
			m_array_creation_expression = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule primary-expression

		// counter of all nodes associated with syntax rule primary-expression
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule primary-expression
		[DataMember (Name = "m_primary_no_array_creation_expression")] public primary_no_array_creation_expression m_primary_no_array_creation_expression { get; private set; }
		[DataMember (Name = "m_array_creation_expression")] public array_creation_expression m_array_creation_expression { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule primary-expression

		// delegate function (callback) prototype associated with syntax rule primary-expression
		public delegate bool primary_expression_Callback (SyntaxTreeCallbackReason reason, primary_expression.production_kind kind, primary_expression p_primary_expression);

		// event associated with syntax rule primary-expression
		public event primary_expression_Callback primary_expression_Event;

		// event trigger associated with syntax rule primary-expression
		public bool Raise_primary_expression_Event (SyntaxTreeCallbackReason reason, primary_expression.production_kind kind, primary_expression p_primary_expression)
		{
			bool? status = primary_expression_Event?.Invoke (reason, kind, p_primary_expression);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule primary-expression
		//
		// traverse syntax tree node associated with any production of syntax rule primary-expression
		//

		public void Traverse (primary_expression p_primary_expression)
		{
			if (p_primary_expression.isLocked())
				return;
			p_primary_expression.dolock();
			primary_expression.production_kind kind = (primary_expression.production_kind) p_primary_expression.kind;
			p_primary_expression.turn_reset ();
			if (Raise_primary_expression_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_primary_expression))
			switch (kind)
			{
				case primary_expression.production_kind.g_primary_expression_1:
					// traverse syntax tree node associated with production
					// primary-expression: primary-no-array-creation-expression

					if (Raise_primary_expression_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_primary_expression))
						Traverse (p_primary_expression.m_primary_no_array_creation_expression);
					p_primary_expression.turn_inc ();
					Raise_primary_expression_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_primary_expression);
				break;
				case primary_expression.production_kind.g_primary_expression_2:
					// traverse syntax tree node associated with production
					// primary-expression: array-creation-expression

					if (Raise_primary_expression_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_primary_expression))
						Traverse (p_primary_expression.m_array_creation_expression);
					p_primary_expression.turn_inc ();
					Raise_primary_expression_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_primary_expression);
				break;
			}
			Raise_primary_expression_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_primary_expression);
			p_primary_expression.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule primary-expression
		//

		public void TraverseCommon (primary_expression p_primary_expression)
		{
			primary_expression.production_kind kind = (primary_expression.production_kind) p_primary_expression.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_primary_expression))
			switch (kind)
			{
				case primary_expression.production_kind.g_primary_expression_1:
					// traverse syntax tree node associated with production
					// primary-expression: primary-no-array-creation-expression

						TraverseCommon (p_primary_expression.m_primary_no_array_creation_expression);
				break;
				case primary_expression.production_kind.g_primary_expression_2:
					// traverse syntax tree node associated with production
					// primary-expression: array-creation-expression

						TraverseCommon (p_primary_expression.m_array_creation_expression);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_primary_expression);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule primary-expression

		//
		// create syntax tree node associated with production
		// primary-expression: primary-no-array-creation-expression

		//

		public primary_expression primary_expression_1 (primary_no_array_creation_expression p_primary_no_array_creation_expression)
		{
			primary_expression p_primary_expression_ref = new primary_expression(p_primary_no_array_creation_expression);
			p_primary_no_array_creation_expression.parent = p_primary_expression_ref;
			Raise_primary_expression_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, primary_expression.production_kind.g_primary_expression_1, p_primary_expression_ref);
			return p_primary_expression_ref;
		}

		//
		// create syntax tree node associated with production
		// primary-expression: array-creation-expression

		//

		public primary_expression primary_expression_2 (array_creation_expression p_array_creation_expression)
		{
			primary_expression p_primary_expression_ref = new primary_expression(p_array_creation_expression);
			p_array_creation_expression.parent = p_primary_expression_ref;
			Raise_primary_expression_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, primary_expression.production_kind.g_primary_expression_2, p_primary_expression_ref);
			return p_primary_expression_ref;
		}
		#endregion
	};
}
