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
	// class associated with syntax rule member-initializer
	//

	[DataContract]
	public class	member_initializer : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule member-initializer
		public enum production_kind : ushort	// enumerated production(s) of syntax rule member-initializer
		{
			g_member_initializer_1 = 1,	// initializer-target '=' initializer-value

		};
		#endregion
		#region production markers associated with the syntax rule member-initializer

		// markers associated with production: member-initializer -> initializer-target '=' initializer-value

		public enum production_marker_1 : ushort
		{
			m_initializer_target,
			m_initializer_value,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule member-initializer

		// Constructor declaration(s) associated with production(s) of syntax rule member-initializer

		//
		// Constructor associated with the following production(s)
		// member-initializer -> initializer-target '=' initializer-value

		//

		public member_initializer (initializer_target p_initializer_target, SyntaxTreeToken p_token, initializer_value p_initializer_value) : base ((uint) ProductionID._member_initializer_ID, (uint) production_kind.g_member_initializer_1)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
			children[0] = m_initializer_target = p_initializer_target;
			children[1] = m_equ_op = p_token;
			children[2] = m_initializer_value = p_initializer_value;
		}

		public member_initializer () { }

		// Copy constructor

		public member_initializer (member_initializer p_member_initializer) : base (p_member_initializer.id, p_member_initializer.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_member_initializer.appInfo;
			switch ((production_kind) p_member_initializer.kind)
			{
				case production_kind.g_member_initializer_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
					if ((children [0] = m_initializer_target = (p_member_initializer.m_initializer_target != null) ? new initializer_target (p_member_initializer.m_initializer_target) : null) != null) m_initializer_target.parent = this;
					if ((children [1] = m_equ_op = (p_member_initializer.m_equ_op != null) ? new SyntaxTreeToken (p_member_initializer.m_equ_op) : null) != null) m_equ_op.parent = this;
					if ((children [2] = m_initializer_value = (p_member_initializer.m_initializer_value != null) ? new initializer_value (p_member_initializer.m_initializer_value) : null) != null) m_initializer_value.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "member_initializer" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new member_initializer (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_initializer_target?.Dispose ();
			m_equ_op?.Dispose ();
			m_initializer_value?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule member-initializer

		// Content changing function(s) associated with production(s) of syntax rule member-initializer

		//
		// Content changing function associated with following production(s)
		// member-initializer -> initializer-target '=' initializer-value

		//

		public void change(initializer_target p_initializer_target, SyntaxTreeToken p_token, initializer_value p_initializer_value)
		{
			_init ();
			this.kind = (uint) production_kind.g_member_initializer_1;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
			children [0] = m_initializer_target = p_initializer_target;
			children [1] = m_equ_op = p_token;
			children [2] = m_initializer_value = p_initializer_value;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule member-initializer
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_initializer_target != null) && m_initializer_target.checkInclusion (element) ||
				(m_equ_op != null) && m_equ_op.checkInclusion (element) ||
				(m_initializer_value != null) && m_initializer_value.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule member-initializer

		//
		// emit production tree node associated with any production of syntax rule member-initializer
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_member_initializer_1:
					// emit syntax tree node associated with production
					// member-initializer: initializer-target '=' initializer-value

					s += m_initializer_target.Emit (depth - 1);
					s += " ";
					s += m_equ_op.Emit (depth - 1);
					s += " ";
					s += m_initializer_value.Emit (depth - 1);
				break;
			}
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule member-initializer
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "member_initializer (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_member_initializer_1:
					// emit syntax tree node associated with production
					// member-initializer: initializer-target '=' initializer-value

					s += m_initializer_target.EmitProductionTree (depth - 1);
					s += ' ';
					s += "equ_op";
					s += ' ';
					s += m_initializer_value.EmitProductionTree (depth - 1);
				break;
			}
			s += ")";
			return s;
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule member-initializer

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule member-initializer with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			member_initializer.production_kind kind = (member_initializer.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case member_initializer.production_kind.g_member_initializer_1:
					// traverse syntax tree node associated with production
					// member-initializer: initializer-target '=' initializer-value

						m_initializer_target.Visit (visitor, appData);
						m_equ_op.Visit (visitor, appData);
						m_initializer_value.Visit (visitor, appData);
				break;
			}
			visitor (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, this, appData);
		}

		// reparent sub-tree

		public override void reparent (SyntaxTreeBase parent)
		{
			this.parent = parent;

			m_initializer_target?.reparent (this);
			m_equ_op?.reparent (this);
			m_initializer_value?.reparent (this);
		}

		//
		// initialize object associated with syntax rule member-initializer
		//

		public void _init ()
		{
			m_initializer_target = null;
			m_equ_op = null;
			m_initializer_value = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule member-initializer

		// counter of all nodes associated with syntax rule member-initializer
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule member-initializer
		[DataMember (Name = "m_initializer_target")] public initializer_target m_initializer_target { get; private set; }
		[DataMember (Name = "m_equ_op")] public SyntaxTreeToken m_equ_op { get; private set; }
		[DataMember (Name = "m_initializer_value")] public initializer_value m_initializer_value { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule member-initializer

		// delegate function (callback) prototype associated with syntax rule member-initializer
		public delegate bool member_initializer_Callback (SyntaxTreeCallbackReason reason, member_initializer.production_kind kind, member_initializer p_member_initializer);

		// event associated with syntax rule member-initializer
		public event member_initializer_Callback member_initializer_Event;

		// event trigger associated with syntax rule member-initializer
		public bool Raise_member_initializer_Event (SyntaxTreeCallbackReason reason, member_initializer.production_kind kind, member_initializer p_member_initializer)
		{
			bool? status = member_initializer_Event?.Invoke (reason, kind, p_member_initializer);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule member-initializer
		//
		// traverse syntax tree node associated with any production of syntax rule member-initializer
		//

		public void Traverse (member_initializer p_member_initializer)
		{
			if (p_member_initializer.isLocked())
				return;
			p_member_initializer.dolock();
			member_initializer.production_kind kind = (member_initializer.production_kind) p_member_initializer.kind;
			p_member_initializer.turn_reset ();
			if (Raise_member_initializer_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_member_initializer))
			switch (kind)
			{
				case member_initializer.production_kind.g_member_initializer_1:
					// traverse syntax tree node associated with production
					// member-initializer: initializer-target '=' initializer-value

					if (Raise_member_initializer_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_member_initializer))
						Traverse (p_member_initializer.m_initializer_target);
					p_member_initializer.turn_inc ();
					if (Raise_member_initializer_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_member_initializer))
						Traverse (p_member_initializer.m_initializer_value);
					p_member_initializer.turn_inc ();
					Raise_member_initializer_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_member_initializer);
				break;
			}
			Raise_member_initializer_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_member_initializer);
			p_member_initializer.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule member-initializer
		//

		public void TraverseCommon (member_initializer p_member_initializer)
		{
			member_initializer.production_kind kind = (member_initializer.production_kind) p_member_initializer.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_member_initializer))
			switch (kind)
			{
				case member_initializer.production_kind.g_member_initializer_1:
					// traverse syntax tree node associated with production
					// member-initializer: initializer-target '=' initializer-value

						TraverseCommon (p_member_initializer.m_initializer_target);
						TraverseCommon (p_member_initializer.m_equ_op);
						TraverseCommon (p_member_initializer.m_initializer_value);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_member_initializer);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule member-initializer

		//
		// create syntax tree node associated with production
		// member-initializer: initializer-target '=' initializer-value

		//

		public member_initializer member_initializer_1 (initializer_target p_initializer_target, SyntaxTreeToken p_token, initializer_value p_initializer_value)
		{
			member_initializer p_member_initializer_ref = new member_initializer(p_initializer_target, p_token, p_initializer_value);
			p_initializer_target.parent = p_member_initializer_ref;
			p_token.parent = p_member_initializer_ref;
			p_initializer_value.parent = p_member_initializer_ref;
			Raise_member_initializer_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, member_initializer.production_kind.g_member_initializer_1, p_member_initializer_ref);
			return p_member_initializer_ref;
		}
		#endregion
	};
}
