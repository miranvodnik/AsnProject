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
	// class associated with syntax rule global-attribute-target
	//

	[DataContract]
	public class	global_attribute_target : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule global-attribute-target
		public enum production_kind : ushort	// enumerated production(s) of syntax rule global-attribute-target
		{
			g_global_attribute_target_1 = 1,	// identifier

		};
		#endregion
		#region production markers associated with the syntax rule global-attribute-target

		// markers associated with production: global-attribute-target -> identifier

		public enum production_marker_1 : ushort
		{
			m_identifier,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule global-attribute-target

		// Constructor declaration(s) associated with production(s) of syntax rule global-attribute-target

		//
		// Constructor associated with the following production(s)
		// global-attribute-target -> identifier

		//

		public global_attribute_target (identifier p_identifier) : base ((uint) ProductionID._global_attribute_target_ID, (uint) production_kind.g_global_attribute_target_1)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_identifier = p_identifier;
		}

		public global_attribute_target () { }

		// Copy constructor

		public global_attribute_target (global_attribute_target p_global_attribute_target) : base (p_global_attribute_target.id, p_global_attribute_target.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_global_attribute_target.appInfo;
			switch ((production_kind) p_global_attribute_target.kind)
			{
				case production_kind.g_global_attribute_target_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_identifier = (p_global_attribute_target.m_identifier != null) ? new identifier (p_global_attribute_target.m_identifier) : null) != null) m_identifier.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "global_attribute_target" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new global_attribute_target (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_identifier?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule global-attribute-target

		// Content changing function(s) associated with production(s) of syntax rule global-attribute-target

		//
		// Content changing function associated with following production(s)
		// global-attribute-target -> identifier

		//

		public void change(identifier p_identifier)
		{
			_init ();
			this.kind = (uint) production_kind.g_global_attribute_target_1;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_identifier = p_identifier;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule global-attribute-target
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_identifier != null) && m_identifier.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule global-attribute-target

		//
		// emit production tree node associated with any production of syntax rule global-attribute-target
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_global_attribute_target_1:
					// emit syntax tree node associated with production
					// global-attribute-target: identifier

					s += m_identifier.Emit (depth - 1);
				break;
			}
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule global-attribute-target
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "global_attribute_target (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_global_attribute_target_1:
					// emit syntax tree node associated with production
					// global-attribute-target: identifier

					s += m_identifier.EmitProductionTree (depth - 1);
				break;
			}
			s += ")";
			return s;
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule global-attribute-target

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule global-attribute-target with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			global_attribute_target.production_kind kind = (global_attribute_target.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case global_attribute_target.production_kind.g_global_attribute_target_1:
					// traverse syntax tree node associated with production
					// global-attribute-target: identifier

						m_identifier.Visit (visitor, appData);
				break;
			}
			visitor (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, this, appData);
		}

		// reparent sub-tree

		public override void reparent (SyntaxTreeBase parent)
		{
			this.parent = parent;

			m_identifier?.reparent (this);
		}

		//
		// initialize object associated with syntax rule global-attribute-target
		//

		public void _init ()
		{
			m_identifier = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule global-attribute-target

		// counter of all nodes associated with syntax rule global-attribute-target
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule global-attribute-target
		[DataMember (Name = "m_identifier")] public identifier m_identifier { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule global-attribute-target

		// delegate function (callback) prototype associated with syntax rule global-attribute-target
		public delegate bool global_attribute_target_Callback (SyntaxTreeCallbackReason reason, global_attribute_target.production_kind kind, global_attribute_target p_global_attribute_target);

		// event associated with syntax rule global-attribute-target
		public event global_attribute_target_Callback global_attribute_target_Event;

		// event trigger associated with syntax rule global-attribute-target
		public bool Raise_global_attribute_target_Event (SyntaxTreeCallbackReason reason, global_attribute_target.production_kind kind, global_attribute_target p_global_attribute_target)
		{
			bool? status = global_attribute_target_Event?.Invoke (reason, kind, p_global_attribute_target);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule global-attribute-target
		//
		// traverse syntax tree node associated with any production of syntax rule global-attribute-target
		//

		public void Traverse (global_attribute_target p_global_attribute_target)
		{
			if (p_global_attribute_target.isLocked())
				return;
			p_global_attribute_target.dolock();
			global_attribute_target.production_kind kind = (global_attribute_target.production_kind) p_global_attribute_target.kind;
			p_global_attribute_target.turn_reset ();
			if (Raise_global_attribute_target_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_global_attribute_target))
			switch (kind)
			{
				case global_attribute_target.production_kind.g_global_attribute_target_1:
					// traverse syntax tree node associated with production
					// global-attribute-target: identifier

					if (Raise_global_attribute_target_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_global_attribute_target))
						Traverse (p_global_attribute_target.m_identifier);
					p_global_attribute_target.turn_inc ();
					Raise_global_attribute_target_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_global_attribute_target);
				break;
			}
			Raise_global_attribute_target_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_global_attribute_target);
			p_global_attribute_target.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule global-attribute-target
		//

		public void TraverseCommon (global_attribute_target p_global_attribute_target)
		{
			global_attribute_target.production_kind kind = (global_attribute_target.production_kind) p_global_attribute_target.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_global_attribute_target))
			switch (kind)
			{
				case global_attribute_target.production_kind.g_global_attribute_target_1:
					// traverse syntax tree node associated with production
					// global-attribute-target: identifier

						TraverseCommon (p_global_attribute_target.m_identifier);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_global_attribute_target);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule global-attribute-target

		//
		// create syntax tree node associated with production
		// global-attribute-target: identifier

		//

		public global_attribute_target global_attribute_target_1 (identifier p_identifier)
		{
			global_attribute_target p_global_attribute_target_ref = new global_attribute_target(p_identifier);
			p_identifier.parent = p_global_attribute_target_ref;
			Raise_global_attribute_target_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, global_attribute_target.production_kind.g_global_attribute_target_1, p_global_attribute_target_ref);
			return p_global_attribute_target_ref;
		}
		#endregion
	};
}
