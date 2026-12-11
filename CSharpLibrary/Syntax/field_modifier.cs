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
	// class associated with syntax rule field-modifier
	//

	[DataContract]
	public class	field_modifier : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule field-modifier
		public enum production_kind : ushort	// enumerated production(s) of syntax rule field-modifier
		{
			g_field_modifier_1 = 1,	// new

			g_field_modifier_2 = 2,	// public

			g_field_modifier_3 = 3,	// protected

			g_field_modifier_4 = 4,	// internal

			g_field_modifier_5 = 5,	// private

			g_field_modifier_6 = 6,	// static

			g_field_modifier_7 = 7,	// readonly

			g_field_modifier_8 = 8,	// volatile

			g_field_modifier_9 = 9,	// unsafe-modifier

		};
		#endregion
		#region production markers associated with the syntax rule field-modifier

		// markers associated with production: field-modifier -> new

		public enum production_marker_1 : ushort
		{
			final
		};

		// markers associated with production: field-modifier -> public

		public enum production_marker_2 : ushort
		{
			final
		};

		// markers associated with production: field-modifier -> protected

		public enum production_marker_3 : ushort
		{
			final
		};

		// markers associated with production: field-modifier -> internal

		public enum production_marker_4 : ushort
		{
			final
		};

		// markers associated with production: field-modifier -> private

		public enum production_marker_5 : ushort
		{
			final
		};

		// markers associated with production: field-modifier -> static

		public enum production_marker_6 : ushort
		{
			final
		};

		// markers associated with production: field-modifier -> readonly

		public enum production_marker_7 : ushort
		{
			final
		};

		// markers associated with production: field-modifier -> volatile

		public enum production_marker_8 : ushort
		{
			final
		};

		// markers associated with production: field-modifier -> unsafe-modifier

		public enum production_marker_9 : ushort
		{
			m_unsafe_modifier,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule field-modifier

		// Constructor declaration(s) associated with production(s) of syntax rule field-modifier

		//
		// Constructor associated with the following production(s)
		// field-modifier -> new

		// field-modifier -> public

		// field-modifier -> protected

		// field-modifier -> internal

		// field-modifier -> private

		// field-modifier -> static

		// field-modifier -> readonly

		// field-modifier -> volatile

		//

		public field_modifier (SyntaxTreeToken p_token, int kind) : base ((uint) ProductionID._field_modifier_ID, (uint) kind)
		{
			++g_counter;
			_init ();
			switch ((production_kind) this.kind)
			{
			case production_kind.g_field_modifier_1:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
				children[0] = m_new = p_token;
				break;
			case production_kind.g_field_modifier_2:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
				children[0] = m_public = p_token;
				break;
			case production_kind.g_field_modifier_3:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
				children[0] = m_protected = p_token;
				break;
			case production_kind.g_field_modifier_4:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
				children[0] = m_internal = p_token;
				break;
			case production_kind.g_field_modifier_5:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
				children[0] = m_private = p_token;
				break;
			case production_kind.g_field_modifier_6:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
				children[0] = m_static = p_token;
				break;
			case production_kind.g_field_modifier_7:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
				children[0] = m_readonly = p_token;
				break;
			case production_kind.g_field_modifier_8:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
				children[0] = m_volatile = p_token;
				break;
			default:
				{
					string[] args = new string[] { "field_modifier" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		//
		// Constructor associated with the following production(s)
		// field-modifier -> unsafe-modifier

		//

		public field_modifier (unsafe_modifier p_unsafe_modifier) : base ((uint) ProductionID._field_modifier_ID, (uint) production_kind.g_field_modifier_9)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_unsafe_modifier = p_unsafe_modifier;
		}

		public field_modifier () { }

		// Copy constructor

		public field_modifier (field_modifier p_field_modifier) : base (p_field_modifier.id, p_field_modifier.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_field_modifier.appInfo;
			switch ((production_kind) p_field_modifier.kind)
			{
				case production_kind.g_field_modifier_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_new = (p_field_modifier.m_new != null) ? new SyntaxTreeToken (p_field_modifier.m_new) : null) != null) m_new.parent = this;
					break;
				case production_kind.g_field_modifier_2:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_public = (p_field_modifier.m_public != null) ? new SyntaxTreeToken (p_field_modifier.m_public) : null) != null) m_public.parent = this;
					break;
				case production_kind.g_field_modifier_3:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_protected = (p_field_modifier.m_protected != null) ? new SyntaxTreeToken (p_field_modifier.m_protected) : null) != null) m_protected.parent = this;
					break;
				case production_kind.g_field_modifier_4:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_internal = (p_field_modifier.m_internal != null) ? new SyntaxTreeToken (p_field_modifier.m_internal) : null) != null) m_internal.parent = this;
					break;
				case production_kind.g_field_modifier_5:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_private = (p_field_modifier.m_private != null) ? new SyntaxTreeToken (p_field_modifier.m_private) : null) != null) m_private.parent = this;
					break;
				case production_kind.g_field_modifier_6:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_static = (p_field_modifier.m_static != null) ? new SyntaxTreeToken (p_field_modifier.m_static) : null) != null) m_static.parent = this;
					break;
				case production_kind.g_field_modifier_7:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_readonly = (p_field_modifier.m_readonly != null) ? new SyntaxTreeToken (p_field_modifier.m_readonly) : null) != null) m_readonly.parent = this;
					break;
				case production_kind.g_field_modifier_8:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_volatile = (p_field_modifier.m_volatile != null) ? new SyntaxTreeToken (p_field_modifier.m_volatile) : null) != null) m_volatile.parent = this;
					break;
				case production_kind.g_field_modifier_9:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_unsafe_modifier = (p_field_modifier.m_unsafe_modifier != null) ? new unsafe_modifier (p_field_modifier.m_unsafe_modifier) : null) != null) m_unsafe_modifier.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "field_modifier" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new field_modifier (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_new?.Dispose ();
			m_public?.Dispose ();
			m_protected?.Dispose ();
			m_internal?.Dispose ();
			m_private?.Dispose ();
			m_static?.Dispose ();
			m_readonly?.Dispose ();
			m_volatile?.Dispose ();
			m_unsafe_modifier?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule field-modifier

		// Content changing function(s) associated with production(s) of syntax rule field-modifier

		//
		// Content changing function associated with following production(s)
		// field-modifier -> new

		// field-modifier -> public

		// field-modifier -> protected

		// field-modifier -> internal

		// field-modifier -> private

		// field-modifier -> static

		// field-modifier -> readonly

		// field-modifier -> volatile

		//

		public void change(SyntaxTreeToken p_token, int kind)
		{
			_init ();
			this.kind = (uint) kind;
			switch ((production_kind) this.kind)
			{
			case production_kind.g_field_modifier_1:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
				children [0] = m_new = p_token;
				break;
			case production_kind.g_field_modifier_2:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
				children [0] = m_public = p_token;
				break;
			case production_kind.g_field_modifier_3:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
				children [0] = m_protected = p_token;
				break;
			case production_kind.g_field_modifier_4:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
				children [0] = m_internal = p_token;
				break;
			case production_kind.g_field_modifier_5:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
				children [0] = m_private = p_token;
				break;
			case production_kind.g_field_modifier_6:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
				children [0] = m_static = p_token;
				break;
			case production_kind.g_field_modifier_7:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
				children [0] = m_readonly = p_token;
				break;
			case production_kind.g_field_modifier_8:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
				children [0] = m_volatile = p_token;
				break;
			default:
				{
					string[] args = new string[] { "field_modifier" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
			reparent (parent);
		}

		//
		// Content changing function associated with following production(s)
		// field-modifier -> unsafe-modifier

		//

		public void change(unsafe_modifier p_unsafe_modifier)
		{
			_init ();
			this.kind = (uint) production_kind.g_field_modifier_9;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_unsafe_modifier = p_unsafe_modifier;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule field-modifier
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_new != null) && m_new.checkInclusion (element) ||
				(m_public != null) && m_public.checkInclusion (element) ||
				(m_protected != null) && m_protected.checkInclusion (element) ||
				(m_internal != null) && m_internal.checkInclusion (element) ||
				(m_private != null) && m_private.checkInclusion (element) ||
				(m_static != null) && m_static.checkInclusion (element) ||
				(m_readonly != null) && m_readonly.checkInclusion (element) ||
				(m_volatile != null) && m_volatile.checkInclusion (element) ||
				(m_unsafe_modifier != null) && m_unsafe_modifier.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule field-modifier

		//
		// emit production tree node associated with any production of syntax rule field-modifier
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_field_modifier_1:
					// emit syntax tree node associated with production
					// field-modifier: new

					s += m_new.Emit (depth - 1);
				break;
				case production_kind.g_field_modifier_2:
					// emit syntax tree node associated with production
					// field-modifier: public

					s += m_public.Emit (depth - 1);
				break;
				case production_kind.g_field_modifier_3:
					// emit syntax tree node associated with production
					// field-modifier: protected

					s += m_protected.Emit (depth - 1);
				break;
				case production_kind.g_field_modifier_4:
					// emit syntax tree node associated with production
					// field-modifier: internal

					s += m_internal.Emit (depth - 1);
				break;
				case production_kind.g_field_modifier_5:
					// emit syntax tree node associated with production
					// field-modifier: private

					s += m_private.Emit (depth - 1);
				break;
				case production_kind.g_field_modifier_6:
					// emit syntax tree node associated with production
					// field-modifier: static

					s += m_static.Emit (depth - 1);
				break;
				case production_kind.g_field_modifier_7:
					// emit syntax tree node associated with production
					// field-modifier: readonly

					s += m_readonly.Emit (depth - 1);
				break;
				case production_kind.g_field_modifier_8:
					// emit syntax tree node associated with production
					// field-modifier: volatile

					s += m_volatile.Emit (depth - 1);
				break;
				case production_kind.g_field_modifier_9:
					// emit syntax tree node associated with production
					// field-modifier: unsafe-modifier

					s += m_unsafe_modifier.Emit (depth - 1);
				break;
			}
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule field-modifier
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "field_modifier (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_field_modifier_1:
					// emit syntax tree node associated with production
					// field-modifier: new

					s += "new";
				break;
				case production_kind.g_field_modifier_2:
					// emit syntax tree node associated with production
					// field-modifier: public

					s += "public";
				break;
				case production_kind.g_field_modifier_3:
					// emit syntax tree node associated with production
					// field-modifier: protected

					s += "protected";
				break;
				case production_kind.g_field_modifier_4:
					// emit syntax tree node associated with production
					// field-modifier: internal

					s += "internal";
				break;
				case production_kind.g_field_modifier_5:
					// emit syntax tree node associated with production
					// field-modifier: private

					s += "private";
				break;
				case production_kind.g_field_modifier_6:
					// emit syntax tree node associated with production
					// field-modifier: static

					s += "static";
				break;
				case production_kind.g_field_modifier_7:
					// emit syntax tree node associated with production
					// field-modifier: readonly

					s += "readonly";
				break;
				case production_kind.g_field_modifier_8:
					// emit syntax tree node associated with production
					// field-modifier: volatile

					s += "volatile";
				break;
				case production_kind.g_field_modifier_9:
					// emit syntax tree node associated with production
					// field-modifier: unsafe-modifier

					s += m_unsafe_modifier.EmitProductionTree (depth - 1);
				break;
			}
			s += ")";
			return s;
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule field-modifier

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule field-modifier with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			field_modifier.production_kind kind = (field_modifier.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case field_modifier.production_kind.g_field_modifier_1:
					// traverse syntax tree node associated with production
					// field-modifier: new

						m_new.Visit (visitor, appData);
				break;
				case field_modifier.production_kind.g_field_modifier_2:
					// traverse syntax tree node associated with production
					// field-modifier: public

						m_public.Visit (visitor, appData);
				break;
				case field_modifier.production_kind.g_field_modifier_3:
					// traverse syntax tree node associated with production
					// field-modifier: protected

						m_protected.Visit (visitor, appData);
				break;
				case field_modifier.production_kind.g_field_modifier_4:
					// traverse syntax tree node associated with production
					// field-modifier: internal

						m_internal.Visit (visitor, appData);
				break;
				case field_modifier.production_kind.g_field_modifier_5:
					// traverse syntax tree node associated with production
					// field-modifier: private

						m_private.Visit (visitor, appData);
				break;
				case field_modifier.production_kind.g_field_modifier_6:
					// traverse syntax tree node associated with production
					// field-modifier: static

						m_static.Visit (visitor, appData);
				break;
				case field_modifier.production_kind.g_field_modifier_7:
					// traverse syntax tree node associated with production
					// field-modifier: readonly

						m_readonly.Visit (visitor, appData);
				break;
				case field_modifier.production_kind.g_field_modifier_8:
					// traverse syntax tree node associated with production
					// field-modifier: volatile

						m_volatile.Visit (visitor, appData);
				break;
				case field_modifier.production_kind.g_field_modifier_9:
					// traverse syntax tree node associated with production
					// field-modifier: unsafe-modifier

						m_unsafe_modifier.Visit (visitor, appData);
				break;
			}
			visitor (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, this, appData);
		}

		// reparent sub-tree

		public override void reparent (SyntaxTreeBase parent)
		{
			this.parent = parent;

			m_new?.reparent (this);
			m_public?.reparent (this);
			m_protected?.reparent (this);
			m_internal?.reparent (this);
			m_private?.reparent (this);
			m_static?.reparent (this);
			m_readonly?.reparent (this);
			m_volatile?.reparent (this);
			m_unsafe_modifier?.reparent (this);
		}

		//
		// initialize object associated with syntax rule field-modifier
		//

		public void _init ()
		{
			m_new = null;
			m_public = null;
			m_protected = null;
			m_internal = null;
			m_private = null;
			m_static = null;
			m_readonly = null;
			m_volatile = null;
			m_unsafe_modifier = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule field-modifier

		// counter of all nodes associated with syntax rule field-modifier
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule field-modifier
		[DataMember (Name = "m_new")] public SyntaxTreeToken m_new { get; private set; }
		[DataMember (Name = "m_public")] public SyntaxTreeToken m_public { get; private set; }
		[DataMember (Name = "m_protected")] public SyntaxTreeToken m_protected { get; private set; }
		[DataMember (Name = "m_internal")] public SyntaxTreeToken m_internal { get; private set; }
		[DataMember (Name = "m_private")] public SyntaxTreeToken m_private { get; private set; }
		[DataMember (Name = "m_static")] public SyntaxTreeToken m_static { get; private set; }
		[DataMember (Name = "m_readonly")] public SyntaxTreeToken m_readonly { get; private set; }
		[DataMember (Name = "m_volatile")] public SyntaxTreeToken m_volatile { get; private set; }
		[DataMember (Name = "m_unsafe_modifier")] public unsafe_modifier m_unsafe_modifier { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule field-modifier

		// delegate function (callback) prototype associated with syntax rule field-modifier
		public delegate bool field_modifier_Callback (SyntaxTreeCallbackReason reason, field_modifier.production_kind kind, field_modifier p_field_modifier);

		// event associated with syntax rule field-modifier
		public event field_modifier_Callback field_modifier_Event;

		// event trigger associated with syntax rule field-modifier
		public bool Raise_field_modifier_Event (SyntaxTreeCallbackReason reason, field_modifier.production_kind kind, field_modifier p_field_modifier)
		{
			bool? status = field_modifier_Event?.Invoke (reason, kind, p_field_modifier);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule field-modifier
		//
		// traverse syntax tree node associated with any production of syntax rule field-modifier
		//

		public void Traverse (field_modifier p_field_modifier)
		{
			if (p_field_modifier.isLocked())
				return;
			p_field_modifier.dolock();
			field_modifier.production_kind kind = (field_modifier.production_kind) p_field_modifier.kind;
			p_field_modifier.turn_reset ();
			if (Raise_field_modifier_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_field_modifier))
			switch (kind)
			{
				case field_modifier.production_kind.g_field_modifier_1:
					// traverse syntax tree node associated with production
					// field-modifier: new

				break;
				case field_modifier.production_kind.g_field_modifier_2:
					// traverse syntax tree node associated with production
					// field-modifier: public

				break;
				case field_modifier.production_kind.g_field_modifier_3:
					// traverse syntax tree node associated with production
					// field-modifier: protected

				break;
				case field_modifier.production_kind.g_field_modifier_4:
					// traverse syntax tree node associated with production
					// field-modifier: internal

				break;
				case field_modifier.production_kind.g_field_modifier_5:
					// traverse syntax tree node associated with production
					// field-modifier: private

				break;
				case field_modifier.production_kind.g_field_modifier_6:
					// traverse syntax tree node associated with production
					// field-modifier: static

				break;
				case field_modifier.production_kind.g_field_modifier_7:
					// traverse syntax tree node associated with production
					// field-modifier: readonly

				break;
				case field_modifier.production_kind.g_field_modifier_8:
					// traverse syntax tree node associated with production
					// field-modifier: volatile

				break;
				case field_modifier.production_kind.g_field_modifier_9:
					// traverse syntax tree node associated with production
					// field-modifier: unsafe-modifier

					if (Raise_field_modifier_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_field_modifier))
						Traverse (p_field_modifier.m_unsafe_modifier);
					p_field_modifier.turn_inc ();
					Raise_field_modifier_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_field_modifier);
				break;
			}
			Raise_field_modifier_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_field_modifier);
			p_field_modifier.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule field-modifier
		//

		public void TraverseCommon (field_modifier p_field_modifier)
		{
			field_modifier.production_kind kind = (field_modifier.production_kind) p_field_modifier.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_field_modifier))
			switch (kind)
			{
				case field_modifier.production_kind.g_field_modifier_1:
					// traverse syntax tree node associated with production
					// field-modifier: new

						TraverseCommon (p_field_modifier.m_new);
				break;
				case field_modifier.production_kind.g_field_modifier_2:
					// traverse syntax tree node associated with production
					// field-modifier: public

						TraverseCommon (p_field_modifier.m_public);
				break;
				case field_modifier.production_kind.g_field_modifier_3:
					// traverse syntax tree node associated with production
					// field-modifier: protected

						TraverseCommon (p_field_modifier.m_protected);
				break;
				case field_modifier.production_kind.g_field_modifier_4:
					// traverse syntax tree node associated with production
					// field-modifier: internal

						TraverseCommon (p_field_modifier.m_internal);
				break;
				case field_modifier.production_kind.g_field_modifier_5:
					// traverse syntax tree node associated with production
					// field-modifier: private

						TraverseCommon (p_field_modifier.m_private);
				break;
				case field_modifier.production_kind.g_field_modifier_6:
					// traverse syntax tree node associated with production
					// field-modifier: static

						TraverseCommon (p_field_modifier.m_static);
				break;
				case field_modifier.production_kind.g_field_modifier_7:
					// traverse syntax tree node associated with production
					// field-modifier: readonly

						TraverseCommon (p_field_modifier.m_readonly);
				break;
				case field_modifier.production_kind.g_field_modifier_8:
					// traverse syntax tree node associated with production
					// field-modifier: volatile

						TraverseCommon (p_field_modifier.m_volatile);
				break;
				case field_modifier.production_kind.g_field_modifier_9:
					// traverse syntax tree node associated with production
					// field-modifier: unsafe-modifier

						TraverseCommon (p_field_modifier.m_unsafe_modifier);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_field_modifier);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule field-modifier

		//
		// create syntax tree node associated with production
		// field-modifier: new

		//

		public field_modifier field_modifier_1 (SyntaxTreeToken p_token)
		{
			field_modifier p_field_modifier_ref = new field_modifier(p_token, 1);
			p_token.parent = p_field_modifier_ref;
			Raise_field_modifier_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, field_modifier.production_kind.g_field_modifier_1, p_field_modifier_ref);
			return p_field_modifier_ref;
		}

		//
		// create syntax tree node associated with production
		// field-modifier: public

		//

		public field_modifier field_modifier_2 (SyntaxTreeToken p_token)
		{
			field_modifier p_field_modifier_ref = new field_modifier(p_token, 2);
			p_token.parent = p_field_modifier_ref;
			Raise_field_modifier_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, field_modifier.production_kind.g_field_modifier_2, p_field_modifier_ref);
			return p_field_modifier_ref;
		}

		//
		// create syntax tree node associated with production
		// field-modifier: protected

		//

		public field_modifier field_modifier_3 (SyntaxTreeToken p_token)
		{
			field_modifier p_field_modifier_ref = new field_modifier(p_token, 3);
			p_token.parent = p_field_modifier_ref;
			Raise_field_modifier_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, field_modifier.production_kind.g_field_modifier_3, p_field_modifier_ref);
			return p_field_modifier_ref;
		}

		//
		// create syntax tree node associated with production
		// field-modifier: internal

		//

		public field_modifier field_modifier_4 (SyntaxTreeToken p_token)
		{
			field_modifier p_field_modifier_ref = new field_modifier(p_token, 4);
			p_token.parent = p_field_modifier_ref;
			Raise_field_modifier_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, field_modifier.production_kind.g_field_modifier_4, p_field_modifier_ref);
			return p_field_modifier_ref;
		}

		//
		// create syntax tree node associated with production
		// field-modifier: private

		//

		public field_modifier field_modifier_5 (SyntaxTreeToken p_token)
		{
			field_modifier p_field_modifier_ref = new field_modifier(p_token, 5);
			p_token.parent = p_field_modifier_ref;
			Raise_field_modifier_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, field_modifier.production_kind.g_field_modifier_5, p_field_modifier_ref);
			return p_field_modifier_ref;
		}

		//
		// create syntax tree node associated with production
		// field-modifier: static

		//

		public field_modifier field_modifier_6 (SyntaxTreeToken p_token)
		{
			field_modifier p_field_modifier_ref = new field_modifier(p_token, 6);
			p_token.parent = p_field_modifier_ref;
			Raise_field_modifier_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, field_modifier.production_kind.g_field_modifier_6, p_field_modifier_ref);
			return p_field_modifier_ref;
		}

		//
		// create syntax tree node associated with production
		// field-modifier: readonly

		//

		public field_modifier field_modifier_7 (SyntaxTreeToken p_token)
		{
			field_modifier p_field_modifier_ref = new field_modifier(p_token, 7);
			p_token.parent = p_field_modifier_ref;
			Raise_field_modifier_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, field_modifier.production_kind.g_field_modifier_7, p_field_modifier_ref);
			return p_field_modifier_ref;
		}

		//
		// create syntax tree node associated with production
		// field-modifier: volatile

		//

		public field_modifier field_modifier_8 (SyntaxTreeToken p_token)
		{
			field_modifier p_field_modifier_ref = new field_modifier(p_token, 8);
			p_token.parent = p_field_modifier_ref;
			Raise_field_modifier_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, field_modifier.production_kind.g_field_modifier_8, p_field_modifier_ref);
			return p_field_modifier_ref;
		}

		//
		// create syntax tree node associated with production
		// field-modifier: unsafe-modifier

		//

		public field_modifier field_modifier_9 (unsafe_modifier p_unsafe_modifier)
		{
			field_modifier p_field_modifier_ref = new field_modifier(p_unsafe_modifier);
			p_unsafe_modifier.parent = p_field_modifier_ref;
			Raise_field_modifier_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, field_modifier.production_kind.g_field_modifier_9, p_field_modifier_ref);
			return p_field_modifier_ref;
		}
		#endregion
	};
}
