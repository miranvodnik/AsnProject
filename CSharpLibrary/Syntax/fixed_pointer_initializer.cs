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
	// class associated with syntax rule fixed-pointer-initializer
	//

	[DataContract]
	public class	fixed_pointer_initializer : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule fixed-pointer-initializer
		public enum production_kind : ushort	// enumerated production(s) of syntax rule fixed-pointer-initializer
		{
			g_fixed_pointer_initializer_1 = 1,	// '&' variable-reference

			g_fixed_pointer_initializer_2 = 2,	// expression

		};
		#endregion
		#region production markers associated with the syntax rule fixed-pointer-initializer

		// markers associated with production: fixed-pointer-initializer -> '&' variable-reference

		public enum production_marker_1 : ushort
		{
			m_variable_reference,
			final
		};

		// markers associated with production: fixed-pointer-initializer -> expression

		public enum production_marker_2 : ushort
		{
			m_expression,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule fixed-pointer-initializer

		// Constructor declaration(s) associated with production(s) of syntax rule fixed-pointer-initializer

		//
		// Constructor associated with the following production(s)
		// fixed-pointer-initializer -> '&' variable-reference

		//

		public fixed_pointer_initializer (SyntaxTreeToken p_token, variable_reference p_variable_reference) : base ((uint) ProductionID._fixed_pointer_initializer_ID, (uint) production_kind.g_fixed_pointer_initializer_1)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 2);
			children[0] = m_and_op = p_token;
			children[1] = m_variable_reference = p_variable_reference;
		}

		//
		// Constructor associated with the following production(s)
		// fixed-pointer-initializer -> expression

		//

		public fixed_pointer_initializer (expression p_expression) : base ((uint) ProductionID._fixed_pointer_initializer_ID, (uint) production_kind.g_fixed_pointer_initializer_2)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_expression = p_expression;
		}

		public fixed_pointer_initializer () { }

		// Copy constructor

		public fixed_pointer_initializer (fixed_pointer_initializer p_fixed_pointer_initializer) : base (p_fixed_pointer_initializer.id, p_fixed_pointer_initializer.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_fixed_pointer_initializer.appInfo;
			switch ((production_kind) p_fixed_pointer_initializer.kind)
			{
				case production_kind.g_fixed_pointer_initializer_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 2);
					if ((children [0] = m_and_op = (p_fixed_pointer_initializer.m_and_op != null) ? new SyntaxTreeToken (p_fixed_pointer_initializer.m_and_op) : null) != null) m_and_op.parent = this;
					if ((children [1] = m_variable_reference = (p_fixed_pointer_initializer.m_variable_reference != null) ? new variable_reference (p_fixed_pointer_initializer.m_variable_reference) : null) != null) m_variable_reference.parent = this;
					break;
				case production_kind.g_fixed_pointer_initializer_2:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_expression = (p_fixed_pointer_initializer.m_expression != null) ? new expression (p_fixed_pointer_initializer.m_expression) : null) != null) m_expression.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "fixed_pointer_initializer" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new fixed_pointer_initializer (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_and_op?.Dispose ();
			m_variable_reference?.Dispose ();
			m_expression?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule fixed-pointer-initializer

		// Content changing function(s) associated with production(s) of syntax rule fixed-pointer-initializer

		//
		// Content changing function associated with following production(s)
		// fixed-pointer-initializer -> '&' variable-reference

		//

		public void change(SyntaxTreeToken p_token, variable_reference p_variable_reference)
		{
			_init ();
			this.kind = (uint) production_kind.g_fixed_pointer_initializer_1;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 2);
			children [0] = m_and_op = p_token;
			children [1] = m_variable_reference = p_variable_reference;
			reparent (parent);
		}

		//
		// Content changing function associated with following production(s)
		// fixed-pointer-initializer -> expression

		//

		public void change(expression p_expression)
		{
			_init ();
			this.kind = (uint) production_kind.g_fixed_pointer_initializer_2;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_expression = p_expression;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule fixed-pointer-initializer
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_and_op != null) && m_and_op.checkInclusion (element) ||
				(m_variable_reference != null) && m_variable_reference.checkInclusion (element) ||
				(m_expression != null) && m_expression.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule fixed-pointer-initializer

		//
		// emit production tree node associated with any production of syntax rule fixed-pointer-initializer
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_fixed_pointer_initializer_1:
					// emit syntax tree node associated with production
					// fixed-pointer-initializer: '&' variable-reference

					s += m_and_op.Emit (depth - 1);
					s += " ";
					s += m_variable_reference.Emit (depth - 1);
				break;
				case production_kind.g_fixed_pointer_initializer_2:
					// emit syntax tree node associated with production
					// fixed-pointer-initializer: expression

					s += m_expression.Emit (depth - 1);
				break;
			}
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule fixed-pointer-initializer
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "fixed_pointer_initializer (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_fixed_pointer_initializer_1:
					// emit syntax tree node associated with production
					// fixed-pointer-initializer: '&' variable-reference

					s += "and_op";
					s += ' ';
					s += m_variable_reference.EmitProductionTree (depth - 1);
				break;
				case production_kind.g_fixed_pointer_initializer_2:
					// emit syntax tree node associated with production
					// fixed-pointer-initializer: expression

					s += m_expression.EmitProductionTree (depth - 1);
				break;
			}
			s += ")";
			return s;
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule fixed-pointer-initializer

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule fixed-pointer-initializer with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			fixed_pointer_initializer.production_kind kind = (fixed_pointer_initializer.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case fixed_pointer_initializer.production_kind.g_fixed_pointer_initializer_1:
					// traverse syntax tree node associated with production
					// fixed-pointer-initializer: '&' variable-reference

						m_and_op.Visit (visitor, appData);
						m_variable_reference.Visit (visitor, appData);
				break;
				case fixed_pointer_initializer.production_kind.g_fixed_pointer_initializer_2:
					// traverse syntax tree node associated with production
					// fixed-pointer-initializer: expression

						m_expression.Visit (visitor, appData);
				break;
			}
			visitor (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, this, appData);
		}

		// reparent sub-tree

		public override void reparent (SyntaxTreeBase parent)
		{
			this.parent = parent;

			m_and_op?.reparent (this);
			m_variable_reference?.reparent (this);
			m_expression?.reparent (this);
		}

		//
		// initialize object associated with syntax rule fixed-pointer-initializer
		//

		public void _init ()
		{
			m_and_op = null;
			m_variable_reference = null;
			m_expression = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule fixed-pointer-initializer

		// counter of all nodes associated with syntax rule fixed-pointer-initializer
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule fixed-pointer-initializer
		[DataMember (Name = "m_and_op")] public SyntaxTreeToken m_and_op { get; private set; }
		[DataMember (Name = "m_variable_reference")] public variable_reference m_variable_reference { get; private set; }
		[DataMember (Name = "m_expression")] public expression m_expression { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule fixed-pointer-initializer

		// delegate function (callback) prototype associated with syntax rule fixed-pointer-initializer
		public delegate bool fixed_pointer_initializer_Callback (SyntaxTreeCallbackReason reason, fixed_pointer_initializer.production_kind kind, fixed_pointer_initializer p_fixed_pointer_initializer);

		// event associated with syntax rule fixed-pointer-initializer
		public event fixed_pointer_initializer_Callback fixed_pointer_initializer_Event;

		// event trigger associated with syntax rule fixed-pointer-initializer
		public bool Raise_fixed_pointer_initializer_Event (SyntaxTreeCallbackReason reason, fixed_pointer_initializer.production_kind kind, fixed_pointer_initializer p_fixed_pointer_initializer)
		{
			bool? status = fixed_pointer_initializer_Event?.Invoke (reason, kind, p_fixed_pointer_initializer);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule fixed-pointer-initializer
		//
		// traverse syntax tree node associated with any production of syntax rule fixed-pointer-initializer
		//

		public void Traverse (fixed_pointer_initializer p_fixed_pointer_initializer)
		{
			if (p_fixed_pointer_initializer.isLocked())
				return;
			p_fixed_pointer_initializer.dolock();
			fixed_pointer_initializer.production_kind kind = (fixed_pointer_initializer.production_kind) p_fixed_pointer_initializer.kind;
			p_fixed_pointer_initializer.turn_reset ();
			if (Raise_fixed_pointer_initializer_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_fixed_pointer_initializer))
			switch (kind)
			{
				case fixed_pointer_initializer.production_kind.g_fixed_pointer_initializer_1:
					// traverse syntax tree node associated with production
					// fixed-pointer-initializer: '&' variable-reference

					if (Raise_fixed_pointer_initializer_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_fixed_pointer_initializer))
						Traverse (p_fixed_pointer_initializer.m_variable_reference);
					p_fixed_pointer_initializer.turn_inc ();
					Raise_fixed_pointer_initializer_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_fixed_pointer_initializer);
				break;
				case fixed_pointer_initializer.production_kind.g_fixed_pointer_initializer_2:
					// traverse syntax tree node associated with production
					// fixed-pointer-initializer: expression

					if (Raise_fixed_pointer_initializer_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_fixed_pointer_initializer))
						Traverse (p_fixed_pointer_initializer.m_expression);
					p_fixed_pointer_initializer.turn_inc ();
					Raise_fixed_pointer_initializer_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_fixed_pointer_initializer);
				break;
			}
			Raise_fixed_pointer_initializer_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_fixed_pointer_initializer);
			p_fixed_pointer_initializer.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule fixed-pointer-initializer
		//

		public void TraverseCommon (fixed_pointer_initializer p_fixed_pointer_initializer)
		{
			fixed_pointer_initializer.production_kind kind = (fixed_pointer_initializer.production_kind) p_fixed_pointer_initializer.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_fixed_pointer_initializer))
			switch (kind)
			{
				case fixed_pointer_initializer.production_kind.g_fixed_pointer_initializer_1:
					// traverse syntax tree node associated with production
					// fixed-pointer-initializer: '&' variable-reference

						TraverseCommon (p_fixed_pointer_initializer.m_and_op);
						TraverseCommon (p_fixed_pointer_initializer.m_variable_reference);
				break;
				case fixed_pointer_initializer.production_kind.g_fixed_pointer_initializer_2:
					// traverse syntax tree node associated with production
					// fixed-pointer-initializer: expression

						TraverseCommon (p_fixed_pointer_initializer.m_expression);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_fixed_pointer_initializer);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule fixed-pointer-initializer

		//
		// create syntax tree node associated with production
		// fixed-pointer-initializer: '&' variable-reference

		//

		public fixed_pointer_initializer fixed_pointer_initializer_1 (SyntaxTreeToken p_token, variable_reference p_variable_reference)
		{
			fixed_pointer_initializer p_fixed_pointer_initializer_ref = new fixed_pointer_initializer(p_token, p_variable_reference);
			p_token.parent = p_fixed_pointer_initializer_ref;
			p_variable_reference.parent = p_fixed_pointer_initializer_ref;
			Raise_fixed_pointer_initializer_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, fixed_pointer_initializer.production_kind.g_fixed_pointer_initializer_1, p_fixed_pointer_initializer_ref);
			return p_fixed_pointer_initializer_ref;
		}

		//
		// create syntax tree node associated with production
		// fixed-pointer-initializer: expression

		//

		public fixed_pointer_initializer fixed_pointer_initializer_2 (expression p_expression)
		{
			fixed_pointer_initializer p_fixed_pointer_initializer_ref = new fixed_pointer_initializer(p_expression);
			p_expression.parent = p_fixed_pointer_initializer_ref;
			Raise_fixed_pointer_initializer_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, fixed_pointer_initializer.production_kind.g_fixed_pointer_initializer_2, p_fixed_pointer_initializer_ref);
			return p_fixed_pointer_initializer_ref;
		}
		#endregion
	};
}
