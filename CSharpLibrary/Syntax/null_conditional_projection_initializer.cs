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
	// class associated with syntax rule null-conditional-projection-initializer
	//

	[DataContract]
	public class	null_conditional_projection_initializer : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule null-conditional-projection-initializer
		public enum production_kind : ushort	// enumerated production(s) of syntax rule null-conditional-projection-initializer
		{
			g_null_conditional_projection_initializer_1 = 1,	// primary-expression '?' '.' simple-name

		};
		#endregion
		#region production markers associated with the syntax rule null-conditional-projection-initializer

		// markers associated with production: null-conditional-projection-initializer -> primary-expression '?' '.' simple-name

		public enum production_marker_1 : ushort
		{
			m_primary_expression,
			m_simple_name,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule null-conditional-projection-initializer

		// Constructor declaration(s) associated with production(s) of syntax rule null-conditional-projection-initializer

		//
		// Constructor associated with the following production(s)
		// null-conditional-projection-initializer -> primary-expression '?' '.' simple-name

		//

		public null_conditional_projection_initializer (primary_expression p_primary_expression, SyntaxTreeToken p_token, SyntaxTreeToken p_token_1, simple_name p_simple_name) : base ((uint) ProductionID._null_conditional_projection_initializer_ID, (uint) production_kind.g_null_conditional_projection_initializer_1)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 4);
			children[0] = m_primary_expression = p_primary_expression;
			children[1] = m_aif_op = p_token;
			children[2] = m_dot = p_token_1;
			children[3] = m_simple_name = p_simple_name;
		}

		public null_conditional_projection_initializer () { }

		// Copy constructor

		public null_conditional_projection_initializer (null_conditional_projection_initializer p_null_conditional_projection_initializer) : base (p_null_conditional_projection_initializer.id, p_null_conditional_projection_initializer.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_null_conditional_projection_initializer.appInfo;
			switch ((production_kind) p_null_conditional_projection_initializer.kind)
			{
				case production_kind.g_null_conditional_projection_initializer_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 4);
					if ((children [0] = m_primary_expression = (p_null_conditional_projection_initializer.m_primary_expression != null) ? new primary_expression (p_null_conditional_projection_initializer.m_primary_expression) : null) != null) m_primary_expression.parent = this;
					if ((children [1] = m_aif_op = (p_null_conditional_projection_initializer.m_aif_op != null) ? new SyntaxTreeToken (p_null_conditional_projection_initializer.m_aif_op) : null) != null) m_aif_op.parent = this;
					if ((children [2] = m_dot = (p_null_conditional_projection_initializer.m_dot != null) ? new SyntaxTreeToken (p_null_conditional_projection_initializer.m_dot) : null) != null) m_dot.parent = this;
					if ((children [3] = m_simple_name = (p_null_conditional_projection_initializer.m_simple_name != null) ? new simple_name (p_null_conditional_projection_initializer.m_simple_name) : null) != null) m_simple_name.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "null_conditional_projection_initializer" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new null_conditional_projection_initializer (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_primary_expression?.Dispose ();
			m_aif_op?.Dispose ();
			m_dot?.Dispose ();
			m_simple_name?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule null-conditional-projection-initializer

		// Content changing function(s) associated with production(s) of syntax rule null-conditional-projection-initializer

		//
		// Content changing function associated with following production(s)
		// null-conditional-projection-initializer -> primary-expression '?' '.' simple-name

		//

		public void change(primary_expression p_primary_expression, SyntaxTreeToken p_token, SyntaxTreeToken p_token_1, simple_name p_simple_name)
		{
			_init ();
			this.kind = (uint) production_kind.g_null_conditional_projection_initializer_1;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 4);
			children [0] = m_primary_expression = p_primary_expression;
			children [1] = m_aif_op = p_token;
			children [2] = m_dot = p_token_1;
			children [3] = m_simple_name = p_simple_name;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule null-conditional-projection-initializer
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_primary_expression != null) && m_primary_expression.checkInclusion (element) ||
				(m_aif_op != null) && m_aif_op.checkInclusion (element) ||
				(m_dot != null) && m_dot.checkInclusion (element) ||
				(m_simple_name != null) && m_simple_name.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule null-conditional-projection-initializer

		//
		// emit production tree node associated with any production of syntax rule null-conditional-projection-initializer
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_null_conditional_projection_initializer_1:
					// emit syntax tree node associated with production
					// null-conditional-projection-initializer: primary-expression '?' '.' simple-name

					s += m_primary_expression.Emit (depth - 1);
					s += " ";
					s += m_aif_op.Emit (depth - 1);
					s += " ";
					s += m_dot.Emit (depth - 1);
					s += " ";
					s += m_simple_name.Emit (depth - 1);
				break;
			}
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule null-conditional-projection-initializer
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "null_conditional_projection_initializer (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_null_conditional_projection_initializer_1:
					// emit syntax tree node associated with production
					// null-conditional-projection-initializer: primary-expression '?' '.' simple-name

					s += m_primary_expression.EmitProductionTree (depth - 1);
					s += ' ';
					s += "aif_op";
					s += ' ';
					s += "dot";
					s += ' ';
					s += m_simple_name.EmitProductionTree (depth - 1);
				break;
			}
			s += ")";
			return s;
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule null-conditional-projection-initializer

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule null-conditional-projection-initializer with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			null_conditional_projection_initializer.production_kind kind = (null_conditional_projection_initializer.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case null_conditional_projection_initializer.production_kind.g_null_conditional_projection_initializer_1:
					// traverse syntax tree node associated with production
					// null-conditional-projection-initializer: primary-expression '?' '.' simple-name

						m_primary_expression.Visit (visitor, appData);
						m_aif_op.Visit (visitor, appData);
						m_dot.Visit (visitor, appData);
						m_simple_name.Visit (visitor, appData);
				break;
			}
			visitor (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, this, appData);
		}

		// reparent sub-tree

		public override void reparent (SyntaxTreeBase parent)
		{
			this.parent = parent;

			m_primary_expression?.reparent (this);
			m_aif_op?.reparent (this);
			m_dot?.reparent (this);
			m_simple_name?.reparent (this);
		}

		//
		// initialize object associated with syntax rule null-conditional-projection-initializer
		//

		public void _init ()
		{
			m_primary_expression = null;
			m_aif_op = null;
			m_dot = null;
			m_simple_name = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule null-conditional-projection-initializer

		// counter of all nodes associated with syntax rule null-conditional-projection-initializer
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule null-conditional-projection-initializer
		[DataMember (Name = "m_primary_expression")] public primary_expression m_primary_expression { get; private set; }
		[DataMember (Name = "m_aif_op")] public SyntaxTreeToken m_aif_op { get; private set; }
		[DataMember (Name = "m_dot")] public SyntaxTreeToken m_dot { get; private set; }
		[DataMember (Name = "m_simple_name")] public simple_name m_simple_name { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule null-conditional-projection-initializer

		// delegate function (callback) prototype associated with syntax rule null-conditional-projection-initializer
		public delegate bool null_conditional_projection_initializer_Callback (SyntaxTreeCallbackReason reason, null_conditional_projection_initializer.production_kind kind, null_conditional_projection_initializer p_null_conditional_projection_initializer);

		// event associated with syntax rule null-conditional-projection-initializer
		public event null_conditional_projection_initializer_Callback null_conditional_projection_initializer_Event;

		// event trigger associated with syntax rule null-conditional-projection-initializer
		public bool Raise_null_conditional_projection_initializer_Event (SyntaxTreeCallbackReason reason, null_conditional_projection_initializer.production_kind kind, null_conditional_projection_initializer p_null_conditional_projection_initializer)
		{
			bool? status = null_conditional_projection_initializer_Event?.Invoke (reason, kind, p_null_conditional_projection_initializer);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule null-conditional-projection-initializer
		//
		// traverse syntax tree node associated with any production of syntax rule null-conditional-projection-initializer
		//

		public void Traverse (null_conditional_projection_initializer p_null_conditional_projection_initializer)
		{
			if (p_null_conditional_projection_initializer.isLocked())
				return;
			p_null_conditional_projection_initializer.dolock();
			null_conditional_projection_initializer.production_kind kind = (null_conditional_projection_initializer.production_kind) p_null_conditional_projection_initializer.kind;
			p_null_conditional_projection_initializer.turn_reset ();
			if (Raise_null_conditional_projection_initializer_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_null_conditional_projection_initializer))
			switch (kind)
			{
				case null_conditional_projection_initializer.production_kind.g_null_conditional_projection_initializer_1:
					// traverse syntax tree node associated with production
					// null-conditional-projection-initializer: primary-expression '?' '.' simple-name

					if (Raise_null_conditional_projection_initializer_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_null_conditional_projection_initializer))
						Traverse (p_null_conditional_projection_initializer.m_primary_expression);
					p_null_conditional_projection_initializer.turn_inc ();
					if (Raise_null_conditional_projection_initializer_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_null_conditional_projection_initializer))
						Traverse (p_null_conditional_projection_initializer.m_simple_name);
					p_null_conditional_projection_initializer.turn_inc ();
					Raise_null_conditional_projection_initializer_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_null_conditional_projection_initializer);
				break;
			}
			Raise_null_conditional_projection_initializer_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_null_conditional_projection_initializer);
			p_null_conditional_projection_initializer.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule null-conditional-projection-initializer
		//

		public void TraverseCommon (null_conditional_projection_initializer p_null_conditional_projection_initializer)
		{
			null_conditional_projection_initializer.production_kind kind = (null_conditional_projection_initializer.production_kind) p_null_conditional_projection_initializer.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_null_conditional_projection_initializer))
			switch (kind)
			{
				case null_conditional_projection_initializer.production_kind.g_null_conditional_projection_initializer_1:
					// traverse syntax tree node associated with production
					// null-conditional-projection-initializer: primary-expression '?' '.' simple-name

						TraverseCommon (p_null_conditional_projection_initializer.m_primary_expression);
						TraverseCommon (p_null_conditional_projection_initializer.m_aif_op);
						TraverseCommon (p_null_conditional_projection_initializer.m_dot);
						TraverseCommon (p_null_conditional_projection_initializer.m_simple_name);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_null_conditional_projection_initializer);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule null-conditional-projection-initializer

		//
		// create syntax tree node associated with production
		// null-conditional-projection-initializer: primary-expression '?' '.' simple-name

		//

		public null_conditional_projection_initializer null_conditional_projection_initializer_1 (primary_expression p_primary_expression, SyntaxTreeToken p_token, SyntaxTreeToken p_token_1, simple_name p_simple_name)
		{
			null_conditional_projection_initializer p_null_conditional_projection_initializer_ref = new null_conditional_projection_initializer(p_primary_expression, p_token, p_token_1, p_simple_name);
			p_primary_expression.parent = p_null_conditional_projection_initializer_ref;
			p_token.parent = p_null_conditional_projection_initializer_ref;
			p_token_1.parent = p_null_conditional_projection_initializer_ref;
			p_simple_name.parent = p_null_conditional_projection_initializer_ref;
			Raise_null_conditional_projection_initializer_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, null_conditional_projection_initializer.production_kind.g_null_conditional_projection_initializer_1, p_null_conditional_projection_initializer_ref);
			return p_null_conditional_projection_initializer_ref;
		}
		#endregion
	};
}
