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
	// class associated with syntax rule binary-operator-declarator
	//

	[DataContract]
	public class	binary_operator_declarator : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule binary-operator-declarator
		public enum production_kind : ushort	// enumerated production(s) of syntax rule binary-operator-declarator
		{
			g_binary_operator_declarator_1 = 1,	// type operator overloadable-binary-operator '(' fixed-parameter ',' fixed-parameter ')'

		};
		#endregion
		#region production markers associated with the syntax rule binary-operator-declarator

		// markers associated with production: binary-operator-declarator -> type operator overloadable-binary-operator '(' fixed-parameter ',' fixed-parameter ')'

		public enum production_marker_1 : ushort
		{
			m_type,
			m_overloadable_binary_operator,
			m_fixed_parameter,
			m_fixed_parameter_1,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule binary-operator-declarator

		// Constructor declaration(s) associated with production(s) of syntax rule binary-operator-declarator

		//
		// Constructor associated with the following production(s)
		// binary-operator-declarator -> type operator overloadable-binary-operator '(' fixed-parameter ',' fixed-parameter ')'

		//

		public binary_operator_declarator (type p_type, SyntaxTreeToken p_token, overloadable_binary_operator p_overloadable_binary_operator, SyntaxTreeToken p_token_1, fixed_parameter p_fixed_parameter, SyntaxTreeToken p_token_2, fixed_parameter p_fixed_parameter_1, SyntaxTreeToken p_token_3) : base ((uint) ProductionID._binary_operator_declarator_ID, (uint) production_kind.g_binary_operator_declarator_1)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 8);
			children[0] = m_type = p_type;
			children[1] = m_operator = p_token;
			children[2] = m_overloadable_binary_operator = p_overloadable_binary_operator;
			children[3] = m_lrb = p_token_1;
			children[4] = m_fixed_parameter = p_fixed_parameter;
			children[5] = m_comma = p_token_2;
			children[6] = m_fixed_parameter_1 = p_fixed_parameter_1;
			children[7] = m_rrb = p_token_3;
		}

		public binary_operator_declarator () { }

		// Copy constructor

		public binary_operator_declarator (binary_operator_declarator p_binary_operator_declarator) : base (p_binary_operator_declarator.id, p_binary_operator_declarator.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_binary_operator_declarator.appInfo;
			switch ((production_kind) p_binary_operator_declarator.kind)
			{
				case production_kind.g_binary_operator_declarator_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 8);
					if ((children [0] = m_type = (p_binary_operator_declarator.m_type != null) ? new type (p_binary_operator_declarator.m_type) : null) != null) m_type.parent = this;
					if ((children [1] = m_operator = (p_binary_operator_declarator.m_operator != null) ? new SyntaxTreeToken (p_binary_operator_declarator.m_operator) : null) != null) m_operator.parent = this;
					if ((children [2] = m_overloadable_binary_operator = (p_binary_operator_declarator.m_overloadable_binary_operator != null) ? new overloadable_binary_operator (p_binary_operator_declarator.m_overloadable_binary_operator) : null) != null) m_overloadable_binary_operator.parent = this;
					if ((children [3] = m_lrb = (p_binary_operator_declarator.m_lrb != null) ? new SyntaxTreeToken (p_binary_operator_declarator.m_lrb) : null) != null) m_lrb.parent = this;
					if ((children [4] = m_fixed_parameter = (p_binary_operator_declarator.m_fixed_parameter != null) ? new fixed_parameter (p_binary_operator_declarator.m_fixed_parameter) : null) != null) m_fixed_parameter.parent = this;
					if ((children [5] = m_comma = (p_binary_operator_declarator.m_comma != null) ? new SyntaxTreeToken (p_binary_operator_declarator.m_comma) : null) != null) m_comma.parent = this;
					if ((children [6] = m_fixed_parameter_1 = (p_binary_operator_declarator.m_fixed_parameter_1 != null) ? new fixed_parameter (p_binary_operator_declarator.m_fixed_parameter_1) : null) != null) m_fixed_parameter_1.parent = this;
					if ((children [7] = m_rrb = (p_binary_operator_declarator.m_rrb != null) ? new SyntaxTreeToken (p_binary_operator_declarator.m_rrb) : null) != null) m_rrb.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "binary_operator_declarator" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new binary_operator_declarator (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_type?.Dispose ();
			m_operator?.Dispose ();
			m_overloadable_binary_operator?.Dispose ();
			m_lrb?.Dispose ();
			m_fixed_parameter?.Dispose ();
			m_fixed_parameter_1?.Dispose ();
			m_comma?.Dispose ();
			m_rrb?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule binary-operator-declarator

		// Content changing function(s) associated with production(s) of syntax rule binary-operator-declarator

		//
		// Content changing function associated with following production(s)
		// binary-operator-declarator -> type operator overloadable-binary-operator '(' fixed-parameter ',' fixed-parameter ')'

		//

		public void change(type p_type, SyntaxTreeToken p_token, overloadable_binary_operator p_overloadable_binary_operator, SyntaxTreeToken p_token_1, fixed_parameter p_fixed_parameter, SyntaxTreeToken p_token_2, fixed_parameter p_fixed_parameter_1, SyntaxTreeToken p_token_3)
		{
			_init ();
			this.kind = (uint) production_kind.g_binary_operator_declarator_1;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 8);
			children [0] = m_type = p_type;
			children [1] = m_operator = p_token;
			children [2] = m_overloadable_binary_operator = p_overloadable_binary_operator;
			children [3] = m_lrb = p_token_1;
			children [4] = m_fixed_parameter = p_fixed_parameter;
			children [5] = m_comma = p_token_2;
			children [6] = m_fixed_parameter_1 = p_fixed_parameter_1;
			children [7] = m_rrb = p_token_3;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule binary-operator-declarator
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_type != null) && m_type.checkInclusion (element) ||
				(m_operator != null) && m_operator.checkInclusion (element) ||
				(m_overloadable_binary_operator != null) && m_overloadable_binary_operator.checkInclusion (element) ||
				(m_lrb != null) && m_lrb.checkInclusion (element) ||
				(m_fixed_parameter != null) && m_fixed_parameter.checkInclusion (element) ||
				(m_fixed_parameter_1 != null) && m_fixed_parameter_1.checkInclusion (element) ||
				(m_comma != null) && m_comma.checkInclusion (element) ||
				(m_rrb != null) && m_rrb.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule binary-operator-declarator

		//
		// emit production tree node associated with any production of syntax rule binary-operator-declarator
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_binary_operator_declarator_1:
					// emit syntax tree node associated with production
					// binary-operator-declarator: type operator overloadable-binary-operator '(' fixed-parameter ',' fixed-parameter ')'

					s += m_type.Emit (depth - 1);
					s += " ";
					s += m_operator.Emit (depth - 1);
					s += " ";
					s += m_overloadable_binary_operator.Emit (depth - 1);
					s += " ";
					s += m_lrb.Emit (depth - 1);
					s += " ";
					s += m_fixed_parameter.Emit (depth - 1);
					s += " ";
					s += m_comma.Emit (depth - 1);
					s += " ";
					s += m_fixed_parameter_1.Emit (depth - 1);
					s += " ";
					s += m_rrb.Emit (depth - 1);
				break;
			}
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule binary-operator-declarator
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "binary_operator_declarator (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_binary_operator_declarator_1:
					// emit syntax tree node associated with production
					// binary-operator-declarator: type operator overloadable-binary-operator '(' fixed-parameter ',' fixed-parameter ')'

					s += m_type.EmitProductionTree (depth - 1);
					s += ' ';
					s += "operator";
					s += ' ';
					s += m_overloadable_binary_operator.EmitProductionTree (depth - 1);
					s += ' ';
					s += "lrb";
					s += ' ';
					s += m_fixed_parameter.EmitProductionTree (depth - 1);
					s += ' ';
					s += "comma";
					s += ' ';
					s += m_fixed_parameter_1.EmitProductionTree (depth - 1);
					s += ' ';
					s += "rrb";
				break;
			}
			s += ")";
			return s;
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule binary-operator-declarator

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule binary-operator-declarator with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			binary_operator_declarator.production_kind kind = (binary_operator_declarator.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case binary_operator_declarator.production_kind.g_binary_operator_declarator_1:
					// traverse syntax tree node associated with production
					// binary-operator-declarator: type operator overloadable-binary-operator '(' fixed-parameter ',' fixed-parameter ')'

						m_type.Visit (visitor, appData);
						m_operator.Visit (visitor, appData);
						m_overloadable_binary_operator.Visit (visitor, appData);
						m_lrb.Visit (visitor, appData);
						m_fixed_parameter.Visit (visitor, appData);
						m_comma.Visit (visitor, appData);
						m_fixed_parameter_1.Visit (visitor, appData);
						m_rrb.Visit (visitor, appData);
				break;
			}
			visitor (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, this, appData);
		}

		// reparent sub-tree

		public override void reparent (SyntaxTreeBase parent)
		{
			this.parent = parent;

			m_type?.reparent (this);
			m_operator?.reparent (this);
			m_overloadable_binary_operator?.reparent (this);
			m_lrb?.reparent (this);
			m_fixed_parameter?.reparent (this);
			m_fixed_parameter_1?.reparent (this);

			m_comma?.reparent (this);
			m_rrb?.reparent (this);
		}

		//
		// initialize object associated with syntax rule binary-operator-declarator
		//

		public void _init ()
		{
			m_type = null;
			m_operator = null;
			m_overloadable_binary_operator = null;
			m_lrb = null;
			m_fixed_parameter = null;
			m_fixed_parameter_1 = null;
			m_comma = null;
			m_rrb = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule binary-operator-declarator

		// counter of all nodes associated with syntax rule binary-operator-declarator
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule binary-operator-declarator
		[DataMember (Name = "m_type")] public type m_type { get; private set; }
		[DataMember (Name = "m_operator")] public SyntaxTreeToken m_operator { get; private set; }
		[DataMember (Name = "m_overloadable_binary_operator")] public overloadable_binary_operator m_overloadable_binary_operator { get; private set; }
		[DataMember (Name = "m_lrb")] public SyntaxTreeToken m_lrb { get; private set; }
		[DataMember (Name = "m_fixed_parameter")] public fixed_parameter m_fixed_parameter { get; private set; }
		[DataMember (Name = "m_fixed_parameter_1")] public fixed_parameter m_fixed_parameter_1 { get; private set; }
		[DataMember (Name = "m_comma")] public SyntaxTreeToken m_comma { get; private set; }
		[DataMember (Name = "m_rrb")] public SyntaxTreeToken m_rrb { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule binary-operator-declarator

		// delegate function (callback) prototype associated with syntax rule binary-operator-declarator
		public delegate bool binary_operator_declarator_Callback (SyntaxTreeCallbackReason reason, binary_operator_declarator.production_kind kind, binary_operator_declarator p_binary_operator_declarator);

		// event associated with syntax rule binary-operator-declarator
		public event binary_operator_declarator_Callback binary_operator_declarator_Event;

		// event trigger associated with syntax rule binary-operator-declarator
		public bool Raise_binary_operator_declarator_Event (SyntaxTreeCallbackReason reason, binary_operator_declarator.production_kind kind, binary_operator_declarator p_binary_operator_declarator)
		{
			bool? status = binary_operator_declarator_Event?.Invoke (reason, kind, p_binary_operator_declarator);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule binary-operator-declarator
		//
		// traverse syntax tree node associated with any production of syntax rule binary-operator-declarator
		//

		public void Traverse (binary_operator_declarator p_binary_operator_declarator)
		{
			if (p_binary_operator_declarator.isLocked())
				return;
			p_binary_operator_declarator.dolock();
			binary_operator_declarator.production_kind kind = (binary_operator_declarator.production_kind) p_binary_operator_declarator.kind;
			p_binary_operator_declarator.turn_reset ();
			if (Raise_binary_operator_declarator_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_binary_operator_declarator))
			switch (kind)
			{
				case binary_operator_declarator.production_kind.g_binary_operator_declarator_1:
					// traverse syntax tree node associated with production
					// binary-operator-declarator: type operator overloadable-binary-operator '(' fixed-parameter ',' fixed-parameter ')'

					if (Raise_binary_operator_declarator_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_binary_operator_declarator))
						Traverse (p_binary_operator_declarator.m_type);
					p_binary_operator_declarator.turn_inc ();
					if (Raise_binary_operator_declarator_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_binary_operator_declarator))
						Traverse (p_binary_operator_declarator.m_overloadable_binary_operator);
					p_binary_operator_declarator.turn_inc ();
					if (Raise_binary_operator_declarator_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_binary_operator_declarator))
						Traverse (p_binary_operator_declarator.m_fixed_parameter);
					p_binary_operator_declarator.turn_inc ();
					if (Raise_binary_operator_declarator_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_binary_operator_declarator))
						Traverse (p_binary_operator_declarator.m_fixed_parameter_1);
					p_binary_operator_declarator.turn_inc ();
					Raise_binary_operator_declarator_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_binary_operator_declarator);
				break;
			}
			Raise_binary_operator_declarator_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_binary_operator_declarator);
			p_binary_operator_declarator.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule binary-operator-declarator
		//

		public void TraverseCommon (binary_operator_declarator p_binary_operator_declarator)
		{
			binary_operator_declarator.production_kind kind = (binary_operator_declarator.production_kind) p_binary_operator_declarator.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_binary_operator_declarator))
			switch (kind)
			{
				case binary_operator_declarator.production_kind.g_binary_operator_declarator_1:
					// traverse syntax tree node associated with production
					// binary-operator-declarator: type operator overloadable-binary-operator '(' fixed-parameter ',' fixed-parameter ')'

						TraverseCommon (p_binary_operator_declarator.m_type);
						TraverseCommon (p_binary_operator_declarator.m_operator);
						TraverseCommon (p_binary_operator_declarator.m_overloadable_binary_operator);
						TraverseCommon (p_binary_operator_declarator.m_lrb);
						TraverseCommon (p_binary_operator_declarator.m_fixed_parameter);
						TraverseCommon (p_binary_operator_declarator.m_comma);
						TraverseCommon (p_binary_operator_declarator.m_fixed_parameter_1);
						TraverseCommon (p_binary_operator_declarator.m_rrb);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_binary_operator_declarator);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule binary-operator-declarator

		//
		// create syntax tree node associated with production
		// binary-operator-declarator: type operator overloadable-binary-operator '(' fixed-parameter ',' fixed-parameter ')'

		//

		public binary_operator_declarator binary_operator_declarator_1 (type p_type, SyntaxTreeToken p_token, overloadable_binary_operator p_overloadable_binary_operator, SyntaxTreeToken p_token_1, fixed_parameter p_fixed_parameter, SyntaxTreeToken p_token_2, fixed_parameter p_fixed_parameter_1, SyntaxTreeToken p_token_3)
		{
			binary_operator_declarator p_binary_operator_declarator_ref = new binary_operator_declarator(p_type, p_token, p_overloadable_binary_operator, p_token_1, p_fixed_parameter, p_token_2, p_fixed_parameter_1, p_token_3);
			p_type.parent = p_binary_operator_declarator_ref;
			p_token.parent = p_binary_operator_declarator_ref;
			p_overloadable_binary_operator.parent = p_binary_operator_declarator_ref;
			p_token_1.parent = p_binary_operator_declarator_ref;
			p_fixed_parameter.parent = p_binary_operator_declarator_ref;
			p_token_2.parent = p_binary_operator_declarator_ref;
			p_fixed_parameter_1.parent = p_binary_operator_declarator_ref;
			p_token_3.parent = p_binary_operator_declarator_ref;
			Raise_binary_operator_declarator_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, binary_operator_declarator.production_kind.g_binary_operator_declarator_1, p_binary_operator_declarator_ref);
			return p_binary_operator_declarator_ref;
		}
		#endregion
	};
}
