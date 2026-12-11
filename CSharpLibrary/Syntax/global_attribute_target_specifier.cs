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
	// class associated with syntax rule global-attribute-target-specifier
	//

	[DataContract]
	public class	global_attribute_target_specifier : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule global-attribute-target-specifier
		public enum production_kind : ushort	// enumerated production(s) of syntax rule global-attribute-target-specifier
		{
			g_global_attribute_target_specifier_1 = 1,	// global-attribute-target ':'

		};
		#endregion
		#region production markers associated with the syntax rule global-attribute-target-specifier

		// markers associated with production: global-attribute-target-specifier -> global-attribute-target ':'

		public enum production_marker_1 : ushort
		{
			m_global_attribute_target,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule global-attribute-target-specifier

		// Constructor declaration(s) associated with production(s) of syntax rule global-attribute-target-specifier

		//
		// Constructor associated with the following production(s)
		// global-attribute-target-specifier -> global-attribute-target ':'

		//

		public global_attribute_target_specifier (global_attribute_target p_global_attribute_target, SyntaxTreeToken p_token) : base ((uint) ProductionID._global_attribute_target_specifier_ID, (uint) production_kind.g_global_attribute_target_specifier_1)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 2);
			children[0] = m_global_attribute_target = p_global_attribute_target;
			children[1] = m_colon = p_token;
		}

		public global_attribute_target_specifier () { }

		// Copy constructor

		public global_attribute_target_specifier (global_attribute_target_specifier p_global_attribute_target_specifier) : base (p_global_attribute_target_specifier.id, p_global_attribute_target_specifier.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_global_attribute_target_specifier.appInfo;
			switch ((production_kind) p_global_attribute_target_specifier.kind)
			{
				case production_kind.g_global_attribute_target_specifier_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 2);
					if ((children [0] = m_global_attribute_target = (p_global_attribute_target_specifier.m_global_attribute_target != null) ? new global_attribute_target (p_global_attribute_target_specifier.m_global_attribute_target) : null) != null) m_global_attribute_target.parent = this;
					if ((children [1] = m_colon = (p_global_attribute_target_specifier.m_colon != null) ? new SyntaxTreeToken (p_global_attribute_target_specifier.m_colon) : null) != null) m_colon.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "global_attribute_target_specifier" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new global_attribute_target_specifier (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_global_attribute_target?.Dispose ();
			m_colon?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule global-attribute-target-specifier

		// Content changing function(s) associated with production(s) of syntax rule global-attribute-target-specifier

		//
		// Content changing function associated with following production(s)
		// global-attribute-target-specifier -> global-attribute-target ':'

		//

		public void change(global_attribute_target p_global_attribute_target, SyntaxTreeToken p_token)
		{
			_init ();
			this.kind = (uint) production_kind.g_global_attribute_target_specifier_1;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 2);
			children [0] = m_global_attribute_target = p_global_attribute_target;
			children [1] = m_colon = p_token;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule global-attribute-target-specifier
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_global_attribute_target != null) && m_global_attribute_target.checkInclusion (element) ||
				(m_colon != null) && m_colon.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule global-attribute-target-specifier

		//
		// emit production tree node associated with any production of syntax rule global-attribute-target-specifier
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_global_attribute_target_specifier_1:
					// emit syntax tree node associated with production
					// global-attribute-target-specifier: global-attribute-target ':'

					s += m_global_attribute_target.Emit (depth - 1);
					s += " ";
					s += m_colon.Emit (depth - 1);
				break;
			}
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule global-attribute-target-specifier
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "global_attribute_target_specifier (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_global_attribute_target_specifier_1:
					// emit syntax tree node associated with production
					// global-attribute-target-specifier: global-attribute-target ':'

					s += m_global_attribute_target.EmitProductionTree (depth - 1);
					s += ' ';
					s += "colon";
				break;
			}
			s += ")";
			return s;
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule global-attribute-target-specifier

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule global-attribute-target-specifier with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			global_attribute_target_specifier.production_kind kind = (global_attribute_target_specifier.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case global_attribute_target_specifier.production_kind.g_global_attribute_target_specifier_1:
					// traverse syntax tree node associated with production
					// global-attribute-target-specifier: global-attribute-target ':'

						m_global_attribute_target.Visit (visitor, appData);
						m_colon.Visit (visitor, appData);
				break;
			}
			visitor (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, this, appData);
		}

		// reparent sub-tree

		public override void reparent (SyntaxTreeBase parent)
		{
			this.parent = parent;

			m_global_attribute_target?.reparent (this);
			m_colon?.reparent (this);
		}

		//
		// initialize object associated with syntax rule global-attribute-target-specifier
		//

		public void _init ()
		{
			m_global_attribute_target = null;
			m_colon = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule global-attribute-target-specifier

		// counter of all nodes associated with syntax rule global-attribute-target-specifier
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule global-attribute-target-specifier
		[DataMember (Name = "m_global_attribute_target")] public global_attribute_target m_global_attribute_target { get; private set; }
		[DataMember (Name = "m_colon")] public SyntaxTreeToken m_colon { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule global-attribute-target-specifier

		// delegate function (callback) prototype associated with syntax rule global-attribute-target-specifier
		public delegate bool global_attribute_target_specifier_Callback (SyntaxTreeCallbackReason reason, global_attribute_target_specifier.production_kind kind, global_attribute_target_specifier p_global_attribute_target_specifier);

		// event associated with syntax rule global-attribute-target-specifier
		public event global_attribute_target_specifier_Callback global_attribute_target_specifier_Event;

		// event trigger associated with syntax rule global-attribute-target-specifier
		public bool Raise_global_attribute_target_specifier_Event (SyntaxTreeCallbackReason reason, global_attribute_target_specifier.production_kind kind, global_attribute_target_specifier p_global_attribute_target_specifier)
		{
			bool? status = global_attribute_target_specifier_Event?.Invoke (reason, kind, p_global_attribute_target_specifier);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule global-attribute-target-specifier
		//
		// traverse syntax tree node associated with any production of syntax rule global-attribute-target-specifier
		//

		public void Traverse (global_attribute_target_specifier p_global_attribute_target_specifier)
		{
			if (p_global_attribute_target_specifier.isLocked())
				return;
			p_global_attribute_target_specifier.dolock();
			global_attribute_target_specifier.production_kind kind = (global_attribute_target_specifier.production_kind) p_global_attribute_target_specifier.kind;
			p_global_attribute_target_specifier.turn_reset ();
			if (Raise_global_attribute_target_specifier_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_global_attribute_target_specifier))
			switch (kind)
			{
				case global_attribute_target_specifier.production_kind.g_global_attribute_target_specifier_1:
					// traverse syntax tree node associated with production
					// global-attribute-target-specifier: global-attribute-target ':'

					if (Raise_global_attribute_target_specifier_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_global_attribute_target_specifier))
						Traverse (p_global_attribute_target_specifier.m_global_attribute_target);
					p_global_attribute_target_specifier.turn_inc ();
					Raise_global_attribute_target_specifier_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_global_attribute_target_specifier);
				break;
			}
			Raise_global_attribute_target_specifier_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_global_attribute_target_specifier);
			p_global_attribute_target_specifier.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule global-attribute-target-specifier
		//

		public void TraverseCommon (global_attribute_target_specifier p_global_attribute_target_specifier)
		{
			global_attribute_target_specifier.production_kind kind = (global_attribute_target_specifier.production_kind) p_global_attribute_target_specifier.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_global_attribute_target_specifier))
			switch (kind)
			{
				case global_attribute_target_specifier.production_kind.g_global_attribute_target_specifier_1:
					// traverse syntax tree node associated with production
					// global-attribute-target-specifier: global-attribute-target ':'

						TraverseCommon (p_global_attribute_target_specifier.m_global_attribute_target);
						TraverseCommon (p_global_attribute_target_specifier.m_colon);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_global_attribute_target_specifier);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule global-attribute-target-specifier

		//
		// create syntax tree node associated with production
		// global-attribute-target-specifier: global-attribute-target ':'

		//

		public global_attribute_target_specifier global_attribute_target_specifier_1 (global_attribute_target p_global_attribute_target, SyntaxTreeToken p_token)
		{
			global_attribute_target_specifier p_global_attribute_target_specifier_ref = new global_attribute_target_specifier(p_global_attribute_target, p_token);
			p_global_attribute_target.parent = p_global_attribute_target_specifier_ref;
			p_token.parent = p_global_attribute_target_specifier_ref;
			Raise_global_attribute_target_specifier_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, global_attribute_target_specifier.production_kind.g_global_attribute_target_specifier_1, p_global_attribute_target_specifier_ref);
			return p_global_attribute_target_specifier_ref;
		}
		#endregion
	};
}
